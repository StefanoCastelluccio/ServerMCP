namespace CastGatekeeperMcp;

// ── Top-level configuration ────────────────────────────────────────────────────

public sealed class AppConfig
{
    public string BaseUrl   { get; set; } = "http://localhost:8080/CAST-RESTAPI/rest";
    public string ApiKey    { get; set; } = string.Empty;
    public string Username  { get; set; } = string.Empty;
    public string Password  { get; set; } = string.Empty;

    public DomainsConfig Domains { get; set; } = new();
    public ServerConfig  Server  { get; set; } = new();
    public HttpConfig    Http    { get; set; } = new();
    public ServiceConfig Service { get; set; } = new();
}

// ── Nested sections ────────────────────────────────────────────────────────────

public sealed class DomainsConfig
{
    public string Default { get; set; } = "AAD";
}

public sealed class ServerConfig
{
    public string Name        { get; set; } = "CAST Gatekeeper MCP";
    public string Description { get; set; } = "Provides access to CAST Dashboards REST API";
    public string Version     { get; set; } = "2.0.0";
    public int    MaxRetries  { get; set; } = 3;
    public int    Timeout     { get; set; } = 30000;
}

public sealed class HttpConfig
{
    public string Host { get; set; } = "127.0.0.1";
    public int    Port { get; set; } = 3100;
    public string Path { get; set; } = "/mcp";
}

public sealed class ServiceConfig
{
    public string Name        { get; set; } = "CastGatekeeperMcp";
    public string DisplayName { get; set; } = "CAST Gatekeeper MCP Server";
    public string Description { get; set; } = "Provides CAST Dashboards data via Model Context Protocol";
}
