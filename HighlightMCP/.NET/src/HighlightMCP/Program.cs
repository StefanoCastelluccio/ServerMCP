using HighlightMCP.ApiClient;
using HighlightMCP.Configuration;
using HighlightMCP.Tools;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------
// Windows Service support
// When deployed as a service, UseWindowsService() sets the working
// directory to the executable's folder so appsettings.json is found.
// When run as a console app (development), it behaves normally.
// -----------------------------------------------------------------------
builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "HighlightMCP";
});

// -----------------------------------------------------------------------
// Configuration
// -----------------------------------------------------------------------
builder.Services.Configure<HighlightOptions>(
    builder.Configuration.GetSection(HighlightOptions.SectionName));

// -----------------------------------------------------------------------
// HTTP Client for Highlight REST API
// Lifetime is Singleton because HighlightApiClient is registered as
// a typed client and its auth headers are set once at startup.
// -----------------------------------------------------------------------
builder.Services.AddHttpClient<HighlightApiClient>();

// -----------------------------------------------------------------------
// MCP Server
// WithHttpTransport() enables the SSE + message HTTP transport.
// Clients connect to GET /sse to open a session, then POST /message
// to send requests.  This is compatible with VS Code Copilot, Claude,
// and any MCP-compliant agentic system that supports HTTP/SSE.
// -----------------------------------------------------------------------
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<ApplicationTools>()
    .WithTools<DomainTools>()
    .WithTools<CloudTools>()
    .WithTools<ComponentTools>()
    .WithTools<MetricsTools>()
    .WithTools<GreenAiTools>();

// -----------------------------------------------------------------------
// Logging
// -----------------------------------------------------------------------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
if (OperatingSystem.IsWindows())
{
#pragma warning disable CA1416
    builder.Logging.AddEventLog(settings =>
    {
        settings.SourceName = "HighlightMCP";
    });
#pragma warning restore CA1416
}

var app = builder.Build();

// -----------------------------------------------------------------------
// Health check endpoint (useful for monitoring the service)
// -----------------------------------------------------------------------
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "HighlightMCP",
    version = "1.0.0",
    timestamp = DateTimeOffset.UtcNow
}));

// -----------------------------------------------------------------------
// MCP endpoints
// MapMcp() registers:
//   GET  /sse      — SSE stream (clients subscribe here)
//   POST /message  — message endpoint (clients send requests here)
// -----------------------------------------------------------------------
app.MapMcp();

app.Run();
