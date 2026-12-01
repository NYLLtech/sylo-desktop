namespace SyloDesktop.Models;

public class Workspace
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Root { get; set; }
    public required string Status { get; set; }
}