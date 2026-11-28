using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SyloDesktop.Services;

public class SyloClient
{
    SyloProcessService server;
    TaskCompletionSource<bool> ready = new();

    public SyloClient()
    {
        var options = new SyloProcessOptions
        {
            FileName = "sylo",
            Arguments = "server",
            RequestTimeout = null,
        };

        server = new SyloProcessService(options);
    }

    public async Task Initialize()
    {
        await server.StartAsync();
        await server.InvokeAsync("initialize", new object?[] {});

        ready.SetResult(true);
    }

    public async Task Shutdown()
    {
        await server.InvokeAsync("shutdown", new object?[] {});
        await server.InvokeAsync("exit", new object?[] {});
        await server.DisposeAsync();
    }

    public async Task<T> Invoke<T>(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default)
    {
        await ready.Task;

        return await server.InvokeAsync<T>(method, arguments, cancellationToken);
    }

    public async Task<string> Ping()
    {
        return await Invoke<string>("ping");
    }
}