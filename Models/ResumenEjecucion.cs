namespace N8nMcp.Models;

public sealed record ResumenEjecucion(
    string Id,
    string Flujo,
    string WorkflowId,
    string Modo,
    string Estado,
    long? DuracionMs,
    string? NodoFallido,
    string? TipoNodo,
    int? HttpCode,
    string?  Mensaje,
    IReadOnlyDictionary<string, string>? ParametrosRelevantes,
    bool? ReintentosActivos
);
