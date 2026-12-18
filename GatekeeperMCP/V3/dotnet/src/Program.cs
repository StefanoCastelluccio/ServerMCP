using System.Net.Http.Headers;
using System.Text;
using CastGatekeeperMcp;
using Serilog;
using Serilog.Events;

// ── Bootstrap Serilog early so fatal startup errors are captured ──────────────
var logDir = Path.Combine(AppContext.BaseDirectory, "Log");
Directory.CreateDirectory(logDir);

// Generate log file name with service startup timestamp
var startupTimestamp = DateTime.Now.ToString("HHMMss-ddMMyyyy");
var logFileName = $"GKMCP{startupTimestamp}.log";

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        Path.Combine(logDir, logFileName),
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ── Load configuration from configuration.conf ────────────────────────────
    var confPath = Path.Combine(AppContext.BaseDirectory, "configuration.conf");
    // Use Sources.Add to avoid ambiguity with ConfigurationManager.Add overloads
    builder.Configuration.Sources.Add(new ConfFileConfigurationSource(confPath));

    // Bind to typed config early so it can be used during host setup
    var cfg = new AppConfig();
    builder.Configuration.Bind(cfg);
    builder.Services.AddSingleton(cfg);

    // ── Host setup ────────────────────────────────────────────────────────────
    builder.Host
        // Enables Windows Service lifecycle when running as a service;
        // falls back to interactive console when run directly.
        .UseWindowsService(o => o.ServiceName = cfg.Service.Name)
        .UseSerilog();

    // ── Kestrel: listen on the configured host/port ───────────────────────────
    builder.WebHost.UseUrls($"http://{cfg.Http.Host}:{cfg.Http.Port}");

    // ── HTTP client for CAST REST API ─────────────────────────────────────────
    builder.Services.AddHttpClient<CastApiClient>((sp, client) =>
    {
        var config = sp.GetRequiredService<AppConfig>();

        // BaseAddress must end with '/' so relative paths resolve correctly
        client.BaseAddress = new Uri(config.BaseUrl.TrimEnd('/') + "/");
        client.Timeout     = TimeSpan.FromMilliseconds(config.Server.Timeout);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        // Authentication: API key takes priority over Basic auth
        if (!string.IsNullOrWhiteSpace(config.ApiKey))
        {
            client.DefaultRequestHeaders.Add("X-API-Key", config.ApiKey);
        }
        else if (!string.IsNullOrWhiteSpace(config.Username) &&
                 !string.IsNullOrWhiteSpace(config.Password))
        {
            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{config.Username}:{config.Password}"));
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);
        }
    });

    // ── MCP server with all CAST tools ────────────────────────────────────────
    builder.Services
        .AddMcpServer()
        .WithHttpTransport()
        .WithTools<CastTools>();

    var app = builder.Build();

    // ── Health endpoint ───────────────────────────────────────────────────────
    app.MapGet("/health", (AppConfig c) => Results.Ok(new
    {
        status    = "ok",
        name      = c.Server.Name,
        version   = c.Server.Version,
        timestamp = DateTime.UtcNow
    }));

    // ── MCP endpoint (Streamable HTTP transport) ──────────────────────────────
    app.MapMcp(cfg.Http.Path);

    Log.Information("──────────────────────────────────────────────────────");
    Log.Information("{Name} v{Version}", cfg.Server.Name, cfg.Server.Version);
    Log.Information("MCP  : http://{Host}:{Port}{Path}", cfg.Http.Host, cfg.Http.Port, cfg.Http.Path);
    Log.Information("Health: http://{Host}:{Port}/health", cfg.Http.Host, cfg.Http.Port);
    Log.Information("CAST API: {BaseUrl}", cfg.BaseUrl);
    Log.Information("──────────────────────────────────────────────────────");

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    Environment.Exit(1);
}
finally
{
    Log.CloseAndFlush();
}
