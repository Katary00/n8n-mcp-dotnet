using System.Text.Json;

namespace N8nMcp.Models;

public sealed record N8nExecution
(
    String Id,
    string Status,
    string Mode, 
    string WorkflowId,
    DateTime? StartedAt,
    DateTime? StoppedAt,
    N8nExecutionData? Data,
    N8nWorkflowSnapshot? WorkflowData);

public sealed record N8nExecutionData( N8nResultData? ResultData);

public sealed record N8nResultData(N8nExecutionError? Error, string? LastNodeExecuted);

public sealed record N8nExecutionError(
    string? Message,
    string? Description,
    string? HttpCode,
    N8nErrorNode? Node
);

public sealed record N8nErrorNode(
    string Name,
    string Type,
    Dictionary<string, JsonElement>? Parameters, bool? RetryOnFail
);

public sealed record N8nWorkflowSnapshot(
    string Id, 
    string Name
);

    