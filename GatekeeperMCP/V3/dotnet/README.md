# CAST Gatekeeper MCP Server (.NET)

A Windows-native **Model Context Protocol (MCP)** server for the CAST Dashboards REST API.

- Written in **.NET 8 C#**
- Delivered as a **self-contained Windows x64 executable** (no runtime installation required)
- Runs as a **Windows Service** or interactively as a console application
- Exposes **28 MCP tools** covering all major areas of the CAST Dashboards API
- Configured via a plain-text **`configuration.conf`** file

---

## Requirements

| Requirement | Version |
|---|---|
| Windows | 10 / 11 / Server 2019+ |
| .NET SDK | 8.0+ (build-time only) |
| CAST Dashboards | 2.12+ with REST API enabled |
| Privileges | Administrator (service install/uninstall/start/stop) |

---

## Project Structure

```
dotnet/
├── src/
│   ├── CastGatekeeperMcp.csproj   # Project file (.NET 8, win-x64, single-file)
│   ├── Program.cs                 # Entry point, DI wiring, Kestrel, MCP setup
│   ├── AppConfig.cs               # Typed configuration classes
│   ├── ConfFileProvider.cs        # Custom IConfigurationProvider for .conf files
│   ├── CastApiClient.cs           # HttpClient wrapper for CAST REST API
│   └── McpTools.cs                # All 28 MCP tool definitions
│
├── configuration.conf             # Runtime configuration (edit before building)
├── build.bat                      # Compile & publish to publish/
├── install.bat                    # Install as Windows Service (run as Administrator)
├── uninstall.bat                  # Remove the Windows Service
├── start.bat                      # Start the service
├── stop.bat                       # Stop the service
├── README.md
└── QUICKSTART.md
```

After running `build.bat` a `publish/` folder is created:

```
publish/
├── castgatekeeper-mcp.exe    # Self-contained executable (~80 MB)
├── configuration.conf        # Copied from root; edit here for the installed service
└── log/                      # Created at runtime
    └── server-YYYYMMDD.log
```

---

## Configuration

All settings live in **`configuration.conf`** (INI-style `key=value`).  
Lines beginning with `#` or `;` are comments.  
Dotted keys (e.g. `http.port`) map to nested sections in the typed config.

### Full Reference

```conf
# ── CAST REST API ──────────────────────────────────────────────────────────────
baseUrl=http://localhost:8080/CAST-RESTAPI/rest

# Authentication — choose ONE:
#   Option A) API key
apiKey=your-api-key-here

#   Option B) Basic auth
username=admin
password=secret

domains.default=AAD

# ── Server metadata ────────────────────────────────────────────────────────────
server.name=CAST Gatekeeper MCP
server.description=Provides access to CAST Dashboards REST API
server.version=2.0.0
server.maxRetries=3
server.timeout=30000          # milliseconds

# ── HTTP listener ──────────────────────────────────────────────────────────────
http.host=127.0.0.1           # use 0.0.0.0 to listen on all interfaces
http.port=3100
http.path=/mcp

# ── Windows Service identity ───────────────────────────────────────────────────
# If you change service.name, update SERVICE_NAME in all .bat files too.
service.name=CastGatekeeperMcp
service.displayName=CAST Gatekeeper MCP Server
service.description=Provides CAST Dashboards data via Model Context Protocol
```

> **Authentication priority:** `apiKey` is used when set; otherwise `username` + `password` (HTTP Basic).

---

## Building

```bat
build.bat
```

This runs `dotnet publish` with the win-x64 / self-contained / single-file flags and copies `configuration.conf` to `publish\`.

> **NuGet packages** — On first build, NuGet downloads the following packages. Verify the latest versions on [nuget.org](https://www.nuget.org):
>
> | Package | Version in .csproj |
> |---|---|
> | `ModelContextProtocol.AspNetCore` | `0.1.0-preview.12` |
> | `Microsoft.Extensions.Hosting.WindowsServices` | `8.0.0` |
> | `Serilog.AspNetCore` | `8.0.3` |
> | `Serilog.Sinks.File` | `6.0.0` |

---

## Service Management

All service commands require **Administrator** privileges.  
Right-click each `.bat` file → **Run as administrator**, or open an elevated command prompt.

### Install

```bat
install.bat
```

1. Verifies that `publish\castgatekeeper-mcp.exe` and `publish\configuration.conf` exist.
2. Removes any previous installation of the service.
3. Creates the service (`sc create`) set to **auto-start**.
4. Configures automatic restart on failure (5 s / 10 s / 30 s).
5. Starts the service immediately.

### Start / Stop

```bat
start.bat
stop.bat
```

### Uninstall

```bat
uninstall.bat
```

Stops and permanently removes the Windows Service.

### Status check

```bat
sc query CastGatekeeperMcp
```

---

## Running Interactively (without a service)

Useful for testing and debugging:

```bat
publish\castgatekeeper-mcp.exe
```

The server logs to the console **and** to `publish\log\server-YYYYMMDD.log`.  
Press `Ctrl+C` to stop.

---

## Endpoints

| Path | Method | Description |
|---|---|---|
| `/mcp` | POST / GET / DELETE | MCP Streamable HTTP transport |
| `/health` | GET | Health check — returns `{ status, name, version, timestamp }` |

---

## MCP Tools Reference

### Domain & Application Structure

| Tool | Required params | Description |
|---|---|---|
| `list_domains` | — | List all domains in the CAST instance |
| `get_domain_info` | `domain` | Domain details |
| `list_applications` | `domain` | All applications in a domain |
| `get_application` | `domain`, `applicationId` | Application details |
| `list_snapshots` | `domain`, `applicationId` | All analysis snapshots |
| `get_snapshot` | `domain`, `applicationId`, `snapshotId` | Snapshot details |

### Health Results & Quality Metrics

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `get_health_results` | `domain` | `applicationId`, `snapshotId`, `qualityIndicators`, `sizingMeasures`, `select` | Business criteria grades |
| `get_quality_indicators` | `domain`, `applicationId`, `snapshotId` | `metricIds` | Quality indicator values |

### Engineering Resources – Violations & Components

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `get_violations` | `domain`, `applicationId`, `snapshotId` | `rulePattern`, `technologies`, `status`, `businessCriterion`, `startRow`, `nbRows` | Failed rule checks; add `businessCriterion` to include Propagation Risk Index |
| `get_components` | `domain`, `applicationId`, `snapshotId`, `healthFactorId` | `startRow`, `nbRows` | Code artifacts filtered by health factor |
| `get_transactions` | `domain`, `applicationId`, `snapshotId` | `businessCriterionId`, `status`, `critical`, `startRow`, `nbRows` | End-to-end execution paths with TRI |

### Action Plan – Summary, Issues, Triggers & Recommendation

#### Read

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `get_action_plan` | `domain`, `applicationId`, `snapshotId` | `status`, `rulePattern`, `tag`, `comment`, `objectFullName`, `objectSamples` | Action plan summary with violation statistics |
| `get_action_plan_issues` | `domain`, `applicationId`, `snapshotId` | `rulePattern`, `status`, `tag`, `comment`, `objectFullName`, `startRow`, `nbRows` | Individual action plan issues (paginated) |
| `get_action_plan_triggers` | `domain`, `applicationId`, `snapshotId` | `rulePattern` | Triggers that auto-add violations at the next snapshot |
| `get_action_plan_recommendation` | `domain`, `applicationId` | `qualityIndicator`, `scoreType`, `goal`, `target`, `append` | Calculate optimal remediations to reach a quality target (read-only) |

#### Write (require elevated CAST roles)

| Tool | Required params | Role | Description |
|---|---|---|---|
| `create_action_plan_triggers` | `domain`, `applicationId`, `triggersJson` | QUALITY_AUTOMATION_MANAGER | Create triggers (POST) |
| `update_action_plan_triggers` | `domain`, `applicationId`, `triggersJson` | QUALITY_AUTOMATION_MANAGER | Update existing triggers (PUT) |
| `delete_action_plan_triggers` | `domain`, `applicationId`, `rulePatternRefsJson` | QUALITY_AUTOMATION_MANAGER | Remove triggers (DELETE) |
| `apply_action_plan_recommendation` | `domain`, `applicationId` | QUALITY_MANAGER | Calculate & apply recommended plan to reach a target (PUT) |
| `inject_action_plan_remediations` | `domain`, `applicationId`, `remediationsJson` | QUALITY_MANAGER | Inject a pre-computed remediation list (POST, AED domain only) |

### Quality Model Configuration

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `get_configuration` | `domain`, `snapshotId` | — | Quality model snapshot |
| `get_quality_rules` | `domain`, `snapshotId` | `ruleId` | Rule patterns & thresholds |
| `get_rule_pattern` | `domain`, `ruleId` | — | Rule rationale & remediation |

### Quality Standards

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `get_quality_standards` | `domain` | `category`, `applicationId`, `snapshotId` | CISQ / OWASP / CWE / ISO-5055 mapping; scope by snapshot when using `applicationId` |

### Server & User Management

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `get_server_info` | — | — | Server status, memory, license |
| `get_user_info` | — | `applicationName`, `dbType` | Current user roles |

### Search & Reporting

| Tool | Required params | Optional params | Description |
|---|---|---|---|
| `search_components` | `domain`, `applicationId`, `snapshotId`, `word` | `mode`, `startRow`, `nbRows` | Lucene full-text component search (paginated) |
| `get_findings_report` | `domain`, `applicationId` | `businessCriteria`, `qualityStandards`, `qualityCategories`, `select`, `findingsLimit`, `surroundingLines` | Detailed findings report with optional code fragments |

---

## Configuring a Client (Claude Desktop / VS Code Copilot)

Add the following to your MCP client configuration, adjusting the host and port if you changed them:

```json
{
  "mcpServers": {
    "cast-gatekeeper": {
      "url": "http://127.0.0.1:3100/mcp"
    }
  }
}
```

---

## Logs

Log files are written to `publish\log\server-YYYYMMDD.log` with daily rotation.  
Up to 14 days of logs are retained automatically.

---

## Troubleshooting

| Symptom | Check |
|---|---|
| Service fails to start | Review `publish\log\server-YYYYMMDD.log`; verify `baseUrl` is reachable |
| `API Error 401` | Verify `apiKey` or `username`/`password` in `configuration.conf` |
| `API Error 404` | Check `baseUrl` path; ensure CAST REST API is enabled |
| Port already in use | Change `http.port` in `configuration.conf` and reinstall service |
| Service not found | Confirm `SERVICE_NAME` in the `.bat` matches `service.name` in config |
| Build errors | Ensure .NET 8 SDK is installed; check NuGet package versions in the `.csproj` |
