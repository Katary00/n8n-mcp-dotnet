using System.Net.Http.Json;
using N8nMcp.Models;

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
}