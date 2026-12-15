using System.Text.Json;
using N8nMcp.Models;

namespace N8nMcp.Mapping;

public static class EjecucionMapper
{
    private static readonly string[] ParametrosUtiles = ["method", "url", "resource", "operation"];

    public static ResumenEjecucion AResumen(N8nExecution ejecucion)
    {
        var error = ejecucion.Data?.ResultData?.Error;
        var nodo = error?.Node;

        long? duracionMs = ejecucion.StartedAt is { } inicio && ejecucion.StoppedAt is { } fin
            ? (long)(fin - inicio).TotalMilliseconds
            : null;

        int? httpCode = int.TryParse(error?.HttpCode, out var codigo) ? codigo : null;

        var parametros = nodo?.Parameters?
            .Where(p => ParametrosUtiles.Contains(p.Key) && p.Value.ValueKind == JsonValueKind.String)
            .ToDictionary(p => p.Key, p => p.Value.GetString()!);

        return new ResumenEjecucion(
            Id: ejecucion.Id,
            Flujo: ejecucion.WorkflowData?.Name ?? "(desconocido)",
            WorkflowId: ejecucion.WorkflowId,
            Modo: ejecucion.Mode == "manual" ? "prueba manual" : "produccion",
            Estado: ejecucion.Status,
            DuracionMs: duracionMs,
            NodoFallido: nodo?.Name ?? ejecucion.Data?.ResultData?.LastNodeExecuted,
            TipoNodo: nodo?.Type?.Replace("n8n-nodes-base.", ""),
            HttpCode: httpCode,
            Mensaje: error?.Message,
            ParametrosRelevantes: parametros is { Count: > 0 } ? parametros : null,
            ReintentosActivos: nodo?.RetryOnFail);
    }
}