using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

// Todos los logs van a stderr, NUNCA a stdout (ver explicación)
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class HerramientasPrueba
{
    [McpServerTool, Description("Saluda a una persona por su nombre. Úsala para comprobar que el servidor MCP responde.")]
    public static string Saludar(
    [Description("Nombre de la persona a saludar")] string nombre,
    [Description("Si es true, usa un saludo formal")] bool formal = false)
    => formal
        ? $"Buenas tardes, {nombre}. El servidor MCP de n8n está funcionando."
        : $"Hola {nombre}, el servidor MCP de n8n está funcionando.";
}