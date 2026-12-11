namespace N8nMcp.Configuration
{
    public sealed class N8nOptions
    {
        public const string Seccion = "N8n";
        public string BaseUrl { get; set; } = "http://localhost:5678/api/v1/";
        public string ApiKey { get; set; }  = string.Empty;
    }
  
}