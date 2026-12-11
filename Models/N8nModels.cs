namespace N8nMcp.Models;

public sealed record N8nWorkflowList(List<N8nWorkflow> Data, string?  NextCursor);

public sealed record N8nWorkflow(
    string Id,
    string Name,
    bool Active,
    DateTime UpdatedAt,
    List<N8nNode>? Nodes
);

public sealed record N8nNode(
    string Name,
    string Type
);
