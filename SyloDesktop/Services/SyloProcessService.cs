using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using StreamJsonRpc;

namespace SyloDesktop.Services;

/// <inheritdoc cref="ISyloProcessService"/>
public sealed class SyloProcessService : ISyloProcessService
{
    private readonly SyloProcessOptions _options;
    private readonly SemaphoreSlim _startLock = new(1, 1);

    private Process? _process;
    private JsonRpc? _rpc;
    private Task? _monitorTask;
    private volatile bool _connected;
    private bool _disposed;

    public SyloProcessService(SyloProcessOptions? options = null)
    {
        _options = options ?? new SyloProcessOptions();
    }

    public bool IsConnected => _connected && _rpc is { IsDisposed: false };

    public int? ExitCode
    {
        get
        {
            var process = _process;
            if (process is null)
                return null;

            try
            {
                return process.HasExited ? process.ExitCode : null;
            }
            catch (Exception ex) when (ex is InvalidOperationException or ObjectDisposedException)
            {
                return null;
            }
        }
    }

    private static int GetExitCode(Process process)
    {
        try
        {
            return process.HasExited ? process.ExitCode : -1;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ObjectDisposedException)
        {
            return -1;
        }
    }

    public event EventHandler<SyloProcessExitedEventArgs>? Exited;

    public event EventHandler<string>? StandardErrorReceived;

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _startLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_connected)
                return;

            if (_process is not null || _rpc is not null)
                throw new InvalidOperationException("The previous sylo process has not been cleaned up yet.");

            var startInfo = new ProcessStartInfo
            {
                FileName = _options.FileName,
                Arguments = _options.Arguments,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };

            if (!string.IsNullOrWhiteSpace(_options.WorkingDirectory))
                startInfo.WorkingDirectory = _options.WorkingDirectory;

            foreach (var (key, value) in _options.EnvironmentVariables)
                startInfo.Environment[key] = value ?? string.Empty;

            Process process;
            try
            {
                process = Process.Start(startInfo)
                    ?? throw new InvalidOperationException("Process.Start returned null.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                throw new InvalidOperationException(
                    $"Failed to start the sylo process '{_options.FileName}'.", ex);
            }

            var formatter = new SystemTextJsonFormatter
            {
                JsonSerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web),
            };

            var handler = new HeaderDelimitedMessageHandler(
                process.StandardInput.BaseStream,
                process.StandardOutput.BaseStream,
                formatter);

            var rpc = new JsonRpc(handler, _options.LocalRpcTarget);
            if (_options.RequestTimeout is { } timeout)
                rpc.OutboundRequestTimeout = timeout;

            _process = process;
            _rpc = rpc;

            try
            {
                rpc.StartListening();
                _connected = true;
                _monitorTask = MonitorAsync(process, rpc);
            }
            catch
            {
                _connected = false;
                _monitorTask = null;
                _rpc = null;
                _process = null;
                rpc.Dispose();
                TryKill(process);
                process.Dispose();
                throw;
            }
        }
        finally
        {
            _startLock.Release();
        }
    }

    public Task InvokeAsync(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default)
        => GetRpc().InvokeWithCancellationAsync(method, arguments, cancellationToken);

    public Task<TResult> InvokeAsync<TResult>(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default)
        => GetRpc().InvokeWithCancellationAsync<TResult>(method, arguments, cancellationToken);

    public async Task NotifyAsync(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var rpc = GetRpc();
        var argumentArray = arguments switch
        {
            null => Array.Empty<object?>(),
            object?[] items => items,
            _ => arguments.ToArray(),
        };

        await rpc.NotifyAsync(method, argumentArray).ConfigureAwait(false);
    }

    public T GetProxy<T>() where T : class => GetRpc().Attach<T>();

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        _connected = false;

        // Wait for any in-progress StartAsync to finish before cleaning up.
        await _startLock.WaitAsync().ConfigureAwait(false);
        _startLock.Release();

        var process = _process;
        var rpc = _rpc;
        var monitorTask = _monitorTask;

        _process = null;
        _rpc = null;
        _monitorTask = null;

        if (process is not null)
            TryCloseStdin(process);

        rpc?.Dispose();

        if (process is not null)
            await WaitForExitWithTimeoutAsync(process, _options.ShutdownTimeout).ConfigureAwait(false);

        if (monitorTask is not null)
        {
            try
            {
                await monitorTask.ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Connection errors during shutdown are expected; nothing actionable remains.
            }
        }

        process?.Dispose();
    }

    private JsonRpc GetRpc()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return _rpc ?? throw new InvalidOperationException(
            "The sylo process is not connected. Call StartAsync first.");
    }

    private async Task MonitorAsync(Process process, JsonRpc rpc)
    {
        try
        {
            var stderrTask = PumpStandardErrorAsync(process);
            var exitTask = process.WaitForExitAsync();
            var completionTask = rpc.Completion;

            await Task.WhenAny(exitTask, completionTask).ConfigureAwait(false);

            if (completionTask.IsCompleted && !exitTask.IsCompleted)
            {
                // The RPC connection dropped while the process is still alive; ask it to shut down.
                TryCloseStdin(process);
                await WaitForExitWithTimeoutAsync(process, _options.ShutdownTimeout).ConfigureAwait(false);
            }
            else
            {
                await exitTask.ConfigureAwait(false);
            }

            try
            {
                await completionTask.ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // A dropped connection is reported through Exited; no need to rethrow here.
            }

            await stderrTask.ConfigureAwait(false);

            Exited?.Invoke(this, new SyloProcessExitedEventArgs(GetExitCode(process)));
        }
        finally
        {
            _connected = false;
        }
    }

    private async Task PumpStandardErrorAsync(Process process)
    {
        try
        {
            string? line;
            while ((line = await process.StandardError.ReadLineAsync().ConfigureAwait(false)) is not null)
                StandardErrorReceived?.Invoke(this, line);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or ObjectDisposedException)
        {
            // The stream was closed during shutdown.
        }
    }

    private static async Task WaitForExitWithTimeoutAsync(Process process, TimeSpan timeout)
    {
        var effectiveTimeout = timeout > TimeSpan.Zero ? timeout : TimeSpan.FromSeconds(5);
        using var cancellation = new CancellationTokenSource(effectiveTimeout);

        try
        {
            await process.WaitForExitAsync(cancellation.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            TryKill(process);
            await process.WaitForExitAsync().ConfigureAwait(false);
        }
    }

    private static void TryCloseStdin(Process process)
    {
        try
        {
            process.StandardInput.Close();
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or ObjectDisposedException)
        {
            // The stream is already closed.
        }
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
        catch (Exception ex) when (ex is InvalidOperationException
                                   or ObjectDisposedException
                                   or System.ComponentModel.Win32Exception
                                   or NotSupportedException)
        {
            // The process has already exited or cannot be killed on this platform.
        }
    }
}
