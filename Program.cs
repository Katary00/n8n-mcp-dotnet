using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using N8nMcp.Configuration;
using N8nMcp.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

// 1. Configuración: los secretos de desarrollo se guardan fuera del proyecto
builder.Configuration.AddUserSecrets<Program>(optional: true);

// 2. Logs siempre a stderr (stdout es exclusivo del protocolo MCP)
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

// 3. Patrón Options: N8nOptions desde la sección "N8n", validado al arrancar
builder.Services
    .AddOptions<N8nOptions>()
    .Bind(builder.Configuration.GetSection(N8nOptions.Seccion))
    .Validate(o => !string.IsNullOrWhiteSpace(o.ApiKey),
              "Falta la API key de n8n (N8n:ApiKey).")
    .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _),
              "N8n:BaseUrl no es una URL válida.")
    .ValidateOnStart();

// 4. Typed HttpClient: N8nClient recibe un HttpClient ya configurado
builder.Services.AddHttpClient<N8nClient>((sp, http) =>
{
    var opciones = sp.GetRequiredService<IOptions<N8nOptions>>().Value;
    http.BaseAddress = new Uri(opciones.BaseUrl);
    http.DefaultRequestHeaders.Add("X-N8N-API-KEY", opciones.ApiKey);
    http.Timeout = TimeSpan.FromSeconds(30);
});

// 5. Servidor MCP
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();