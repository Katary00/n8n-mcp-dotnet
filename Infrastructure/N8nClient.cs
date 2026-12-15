using System.Net.Http.Json;
using N8nMcp.Models;
using System.Net;

namespace N8nMcp.Infrastructure;

public sealed class N8nClient(HttpClient http)
{
    public async Task<N8nWorkflowList> GetWorkflowsAsync(CancellationToken ct = default)
    {   
        using var response = await http.GetAsync("workflows?limit=100", ct);
        response.EnsureSuccessStatusCode();

        return  await response.Content.ReadFromJsonAsync<N8nWorkflowList>(ct) 
                ?? throw new InvalidOperationException("n8n devolvió una respuesta vacia");

    }

    public async Task<N8nExecution?> GetExecutionAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync(
            $"executions/{Uri.EscapeDataString(id)}?includeData=true", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<N8nExecution>(ct);
    }

}