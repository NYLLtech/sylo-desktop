namespace SyloDesktop.Services.SyloProtocol;

public record ServerInfo(string name, string version);
public record InitializeResult(int version, ServerInfo serverInfo);
public record WorkspaceOpenResult(int workspaceId, string root, int version);
