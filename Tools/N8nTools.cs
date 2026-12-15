using ModelContextProtocol;
using ModelContextProtocol.Server;
using N8nMcp.Infrastructure;
using N8nMcp.Mapping;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace N8nMcp.Tools;

[McpServerToolType]
public sealed class N8nTools(N8nClient n8n)
{
    [McpServerTool(Name = "listar_flujos")]
    [Description("Lista los flujos (workflows) de n8n con su id, nombre, si están publicados y cuántos nodos tienen. " +
                 "Úsala para encontrar el id de un flujo antes de consultar sus ejecuciones.")]
    public async Task<string> ListarFlujos(CancellationToken ct)
    {
        try
        {
            var lista = await n8n.GetWorkflowsAsync(ct);

            var resumen = lista.Data.Select(w => new
            {
                id = w.Id,
                nombre = w.Name,
                publicado = w.Active,
                nodos = w.Nodes?.Count ?? 0,
                actualizado = w.UpdatedAt
            });

            return JsonSerializer.Serialize(resumen);
        }
        catch (HttpRequestException ex)
        {
            throw new McpException(
                $"No se pudo consultar n8n ({(int?)ex.StatusCode}). " +
                "Verifica que n8n esté corriendo y que la API key sea válida.");
        }
    }


    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    [McpServerTool(Name = "ver_ejecucion")]
    [Description("Obtiene el resumen de una ejecución de n8n por su id: flujo, estado, duración, nodo que falló, " +
             "código HTTP, mensaje de error y parámetros relevantes del nodo. Úsala para diagnosticar por qué falló un flujo.")]
    public async Task<string> VerEjecucion(
    [Description("Id de la ejecución, por ejemplo '18'. Aparece en el historial de ejecuciones y en las alertas de error.")] string id,
    CancellationToken ct)
    {
        try
        {
            var ejecucion = await n8n.GetExecutionAsync(id, ct)
            ?? throw new McpException($"No existe una ejecución con id '{id}'. Verifica el id con el historial de ejecuciones.");

            return JsonSerializer.Serialize(EjecucionMapper.AResumen(ejecucion), Json);
        }
        catch (HttpRequestException ex)
        {
            throw new McpException($"No se pudo consultar n8n ({(int?)ex.StatusCode}). " +
            "Verifica que n8n esté corriendo y que la API key sea válida.");
        }
    }


}