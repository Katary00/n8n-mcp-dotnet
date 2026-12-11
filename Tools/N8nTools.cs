using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using N8nMcp.Infrastructure;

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
}