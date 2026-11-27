using System;
using System.Collections.Generic;

namespace SyloDesktop.Services;

/// <summary>
/// Options used by <see cref="SyloProcessService"/> when spawning the sylo process.
/// </summary>
public sealed class SyloProcessOptions
{
    /// <summary>
    /// The sylo executable to spawn. Can be an absolute path or a command resolvable via PATH.
    /// Defaults to <c>sylo</c>.
    /// </summary>
    public string FileName { get; set; } = "sylo";

    /// <summary>
    /// Command-line arguments passed to the sylo process.
    /// </summary>
    public string Arguments { get; set; } = string.Empty;

    /// <summary>
    /// Working directory for the sylo process. When null, the current directory is used.
    /// </summary>
    public string? WorkingDirectory { get; set; }

    /// <summary>
    /// Environment variables to add to or override in the sylo process.
    /// </summary>
    public IDictionary<string, string?> EnvironmentVariables { get; } =
        new Dictionary<string, string?>();

    /// <summary>
    /// An optional object whose public methods the sylo process may invoke over JSON-RPC.
    /// </summary>
    public object? LocalRpcTarget { get; set; }

    /// <summary>
    /// Timeout applied to each outbound request. When null, requests never time out.
    /// </summary>
    public TimeSpan? RequestTimeout { get; set; }

    /// <summary>
    /// How long to wait for the process to exit gracefully before killing it. Defaults to 5 seconds.
    /// </summary>
    public TimeSpan ShutdownTimeout { get; set; } = TimeSpan.FromSeconds(5);
}
