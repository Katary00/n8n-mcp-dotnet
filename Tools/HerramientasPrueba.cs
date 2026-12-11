using System.ComponentModel;
using ModelContextProtocol.Server;

namespace N8nMcp.Tools;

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