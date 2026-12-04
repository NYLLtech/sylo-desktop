using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using SyloDesktop.Models;
using SyloDesktop.Services.SyloProtocol;

namespace SyloDesktop.Services;

public class Sylo : IAsyncDisposable
{
    private readonly SyloClient _client;
    private readonly List<Workspace> _workspaces;

    public Sylo()
    {
        _client = new();
        _workspaces = [];
    }

    async public Task Initialize()
    {
        await _client.Initialize();
    }

    async public ValueTask DisposeAsync()
    {
        foreach (Workspace workspace in _workspaces)
        {
            Console.WriteLine($"Closing {workspace.Name}...");

            await _client.CloseWorkspace(workspace.Id);
        }

        await _client.DisposeAsync();

        GC.SuppressFinalize(this);
    }


    async public Task<string> Ping()
    {
        return await _client.Ping();
    }

    async public Task<Workspace> OpenWorkspace(string path)
    {
        WorkspaceOpenResult result = await _client.OpenWorkspace(path);

        Workspace workspace = new()
        {
            Id = result.workspaceId,
            Name = result.root,
            Root = result.root,
            Status = "",
        };

        _workspaces.Add(workspace);

        return workspace;
    }

    async public Task<ReadOnlyCollection<Workspace>> GetWorkspaces()
    {
        return _workspaces.AsReadOnly();
    }
}