using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SyloDesktop.Services.SyloProtocol;

namespace SyloDesktop.Services;

public sealed class SyloClient : IAsyncDisposable
{
    private readonly SyloProcessService _server;
    private readonly TaskCompletionSource<bool> _ready = new();
    private int _isShutdown;

    private ServerInfo serverInfo;

    public SyloClient()
    {
        var options = new SyloProcessOptions
        {
            FileName = "sylo",
            Arguments = "server",
            RequestTimeout = null,
        };

        _server = new SyloProcessService(options);
    }

    public async Task Initialize()
    {
        try
        {    
            await _server.StartAsync().ConfigureAwait(false);

            InitializeResult result = await _server.InvokeAsync<InitializeResult>("initialize").ConfigureAwait(false);
            serverInfo = result.serverInfo;

            _ready.SetResult(true);
        }
        catch (Exception exception)
        {
            _ready.SetException(exception);

            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _isShutdown, 1) == 1) return;

        _isShutdown = 1;

        try
        {
            await _server.InvokeAsync("shutdown").ConfigureAwait(false);
            await _server.NotifyAsync("exit").ConfigureAwait(false);
        }
        catch {}
        finally
        {
            await _server.DisposeAsync().ConfigureAwait(false);
        }
    }

    public async Task Invoke(
        string method,
        object? arguments = null,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isShutdown == 1, this);

        await _ready.Task;

        await _server.InvokeAsync(method, arguments, cancellationToken).ConfigureAwait(false);
    }

    public async Task<T> Invoke<T>(
        string method,
        object? arguments = null,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isShutdown == 1, this);

        await _ready.Task;

        return await _server.InvokeAsync<T>(method, arguments, cancellationToken).ConfigureAwait(false);
    }

    public ServerInfo GetServerInfo() => serverInfo;

    public Task<string> Ping() => Invoke<string>("ping");

    public Task<WorkspaceOpenResult> OpenWorkspace(string path) => Invoke<WorkspaceOpenResult>("workspace/open", new { path });
    public Task CloseWorkspace(int id) => Invoke("workspace/close", new { id });
}