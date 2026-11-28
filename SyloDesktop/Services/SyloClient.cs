using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SyloDesktop.Services;

public sealed class SyloClient : IAsyncDisposable
{
    private readonly SyloProcessService _server;
    private readonly TaskCompletionSource<bool> _ready = new();
    private int _isShutdown;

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
            await _server.InvokeAsync("initialize").ConfigureAwait(false);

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

    public async Task<T> Invoke<T>(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isShutdown == 1, this);

        await _ready.Task;

        return await _server.InvokeAsync<T>(method, arguments, cancellationToken).ConfigureAwait(false);
    }

    public Task<string> Ping() => Invoke<string>("ping");
}