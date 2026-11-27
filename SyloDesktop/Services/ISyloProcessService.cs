using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SyloDesktop.Services;

/// <summary>
/// Spawns a sylo process and communicates with it over JSON-RPC on standard input/output.
/// </summary>
/// <remarks>
/// The sylo process must speak StreamJsonRpc's header-delimited JSON protocol on stdin/stdout.
/// It must not write anything else to stdout, since that would corrupt the RPC stream.
/// </remarks>
public interface ISyloProcessService : IAsyncDisposable
{
    /// <summary>
    /// Gets a value indicating whether the RPC connection to a running sylo process is active.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets the exit code of the sylo process once it has exited; otherwise null.
    /// </summary>
    int? ExitCode { get; }

    /// <summary>
    /// Raised when the sylo process exits.
    /// </summary>
    event EventHandler<SyloProcessExitedEventArgs>? Exited;

    /// <summary>
    /// Raised for each line written by the sylo process to standard error.
    /// </summary>
    event EventHandler<string>? StandardErrorReceived;

    /// <summary>
    /// Spawns the sylo process and starts listening for JSON-RPC messages.
    /// Calling this while already connected is a no-op.
    /// </summary>
    Task StartAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Invokes a method on the sylo process and waits for its response.
    /// </summary>
    Task InvokeAsync(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Invokes a method on the sylo process and deserializes its result.
    /// </summary>
    Task<TResult> InvokeAsync<TResult>(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a one-way notification to the sylo process. No response is expected.
    /// </summary>
    Task NotifyAsync(
        string method,
        IReadOnlyList<object?>? arguments = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a strongly typed proxy for the sylo process's RPC contract.
    /// </summary>
    /// <remarks>
    /// The proxy shares the underlying connection, so it must not be disposed separately.
    /// Dispose this service instead.
    /// </remarks>
    T GetProxy<T>() where T : class;
}
