using System;

namespace SyloDesktop.Services;

/// <summary>
/// Reports that the spawned sylo process has exited.
/// </summary>
public sealed class SyloProcessExitedEventArgs : EventArgs
{
    public SyloProcessExitedEventArgs(int exitCode) => ExitCode = exitCode;

    /// <summary>
    /// The exit code reported by the sylo process.
    /// </summary>
    public int ExitCode { get; }
}
