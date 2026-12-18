# HighlightMCP — Configuration Reference

Full reference for all configuration options, deployment scenarios, and client setup.

---

## Configuration File

The primary configuration file is `appsettings.json`, located next to the `HighlightMCP.exe` executable in the `publish\` folder.

Changes to `appsettings.json` take effect after restarting the service:
```bat
scripts\stop-service.bat
scripts\start-service.bat
```

---

## `Highlight` Section

All Highlight API connection settings live under the `"Highlight"` key.

```json
{
  "Highlight": {
    "BaseUrl":        "https://rpa.casthighlight.com/Highlight/WS2/",
    "BearerToken":    "",
    "Username":       "",
    "Password":       "",
    "CompanyId":      0,
    "DefaultDomainId": 0,
    "TimeoutSeconds": 30
  }
}
```

| Property | Type | Default | Description |
|---|---|---|---|
| `BaseUrl` | string | `https://rpa.casthighlight.com/Highlight/WS2/` | Full base URL of the Highlight REST API. Must end with `/WS2/`. |
| `BearerToken` | string | *(empty)* | API Bearer token. **Takes priority over Username/Password.** |
| `Username` | string | *(empty)* | Basic auth username (email). Used only if `BearerToken` is empty. |
| `Password` | string | *(empty)* | Basic auth password. Used only if `BearerToken` is empty. |
| `CompanyId` | int | `0` | Your Highlight company ID. Required for `GetCompanyInfo`. |
| `DefaultDomainId` | int | `0` | Default domain used when MCP tools are called without an explicit `domainId`. Set this to avoid specifying the domain on every tool call. |
| `TimeoutSeconds` | int | `30` | HTTP request timeout (seconds). Increase for slow connections. |

### Base URL by Deployment Type

| Highlight Instance | BaseUrl |
|---|---|
| RPA Cloud (CAST hosted) | `https://rpa.casthighlight.com/Highlight/WS2/` |
| On-premise (IIS) | `https://your-server.company.com/Highlight/WS2/` |
| On-premise (Docker) | `http://highlight-server:8080/Highlight/WS2/` |

### Obtaining a Bearer Token

1. Log in to Highlight
2. Click your user avatar (top-right) → **API Token Management**
3. Click **Generate Token** and copy the value
4. Paste into `appsettings.json` → `BearerToken`

Reference: [Highlight API Token documentation](https://doc.casthighlight.com/feature-focus-api-cli-user-token-management/)

---

## Server Binding (`Urls`)

Controls what address and port the MCP HTTP server listens on.

```json
{
  "Urls": "http://0.0.0.0:5050"
}
```

| Scenario | `Urls` value |
|---|---|
| Accessible from all network interfaces (default) | `http://0.0.0.0:5050` |
| Localhost only (most secure for single-machine use) | `http://127.0.0.1:5050` |
| Custom port | `http://0.0.0.0:8765` |
| Multiple bindings | `http://0.0.0.0:5050;https://0.0.0.0:5051` |

> **Security recommendation**: If your AI client runs on the same machine as the service, use `http://127.0.0.1:5050` to prevent external access.

---

## Logging

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "HighlightMCP": "Information"
    }
  }
}
```

When running as a Windows service, logs are written to the **Windows Event Log** (source: `HighlightMCP`). View them in:
- **Event Viewer** → *Windows Logs* → *Application* → filter by source `HighlightMCP`

For development, set `"Default": "Debug"` to see all HTTP requests.

---

## Client Configuration

### VS Code — `mcp.json`

**File location**: `%APPDATA%\Code\User\mcp.json`

```json
{
  "servers": {
    "highlight": {
      "type": "sse",
      "url": "http://localhost:5050/sse",
      "label": "CAST Highlight",
      "description": "CAST Highlight portfolio analysis tools"
    }
  }
}
```

**Notes**:
- The `type: "sse"` specifies the HTTP/SSE transport
- Replace `localhost:5050` if you changed the port or run the server on a different host
- After editing `mcp.json`, reload VS Code (or use *Developer: Reload Window*)
- In GitHub Copilot Chat, switch to **Agent mode** to use MCP tools

**Full example** (if you have other MCP servers):
```json
{
  "servers": {
    "highlight": {
      "type": "sse",
      "url": "http://localhost:5050/sse",
      "label": "CAST Highlight"
    },
    "other-server": {
      "type": "stdio",
      "command": "other-mcp-server"
    }
  }
}
```

---

### Claude Desktop — `claude_desktop_config.json`

**File location**:
- Windows: `%APPDATA%\Claude\claude_desktop_config.json`
- macOS: `~/Library/Application Support/Claude/claude_desktop_config.json`

```json
{
  "mcpServers": {
    "highlight": {
      "type": "sse",
      "url": "http://localhost:5050/sse"
    }
  }
}
```

**Notes**:
- Requires Claude Desktop version that supports SSE MCP servers
- Restart Claude Desktop after editing the config
- The Highlight tools appear in the tools panel (hammer icon) in conversations

**With existing servers**:
```json
{
  "mcpServers": {
    "highlight": {
      "type": "sse",
      "url": "http://localhost:5050/sse"
    },
    "filesystem": {
      "command": "npx",
      "args": ["-y", "@modelcontextprotocol/server-filesystem", "C:\\Projects"]
    }
  }
}
```

---

### Generic Agentic Systems (LangChain, AutoGen, Semantic Kernel, etc.)

Connect via the standard MCP HTTP/SSE protocol:

| Endpoint | Method | Purpose |
|---|---|---|
| `http://localhost:5050/sse` | GET | Open SSE session — receive server events |
| `http://localhost:5050/message` | POST | Send MCP requests (JSON-RPC) |
| `http://localhost:5050/health` | GET | Health check |

**MCP Session flow**:
1. `GET /sse` — receive `endpoint` event with the message URL
2. `POST /message?sessionId={id}` — send `initialize` request
3. `POST /message?sessionId={id}` — send `tools/list` to discover tools
4. `POST /message?sessionId={id}` — send `tools/call` to invoke a tool

**Example: List tools (curl)**
```bash
# Step 1: establish SSE session
curl -N http://localhost:5050/sse &

# Step 2: send initialize (sessionId from SSE event)
curl -X POST "http://localhost:5050/message?sessionId=SESSION_ID" \
  -H "Content-Type: application/json" \
  -d '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2024-11-05","capabilities":{},"clientInfo":{"name":"test","version":"1.0"}}}'
```

---

## Environment-Specific Configuration

### Development (local testing)

Use `appsettings.Development.json` which is automatically loaded when the `ASPNETCORE_ENVIRONMENT` environment variable is set to `Development`:

```bat
set ASPNETCORE_ENVIRONMENT=Development
publish\HighlightMCP.exe
```

### Production (Windows Service)

The Windows service always loads `appsettings.json` from its working directory (the `publish\` folder). Override with environment variables if needed:

```bat
:: Set environment variable for the service process
sc config HighlightMCP start= auto
```

Or use the `Environment` block in `appsettings.json`:
```json
{
  "Highlight": {
    "BearerToken": ""
  }
}
```

### Multiple Highlight Instances

To run two MCP servers pointing to different Highlight instances, copy the `publish\` folder twice with different configurations and use different ports:

```
publish-rpa\     → appsettings.json: BaseUrl=rpa, Urls=:5050
publish-onprem\  → appsettings.json: BaseUrl=on-prem, Urls=:5051
```

Install each as a separate service with unique service names.

---

## Security Hardening

### 1. Restrict network binding
```json
{ "Urls": "http://127.0.0.1:5050" }
```

### 2. Enable Windows Firewall rule (if needed for remote access)
```powershell
New-NetFirewallRule -DisplayName "HighlightMCP" -Direction Inbound `
  -Protocol TCP -LocalPort 5050 -Action Allow `
  -RemoteAddress 10.0.0.0/8   # restrict to internal network
```

### 3. HTTPS with reverse proxy (recommended for production)

Place IIS or nginx in front of HighlightMCP with TLS termination:

**IIS Application Request Routing** example — route `https://your-host/highlight-mcp/sse` to `http://localhost:5050/sse`.

**nginx** example:
```nginx
location /highlight-mcp/ {
    proxy_pass http://127.0.0.1:5050/;
    proxy_http_version 1.1;
    proxy_set_header Connection "";      # required for SSE
    proxy_buffering off;                  # required for SSE
    proxy_cache off;
    proxy_read_timeout 86400s;
}
```

Then update VS Code / Claude config to use `https://your-host/highlight-mcp/sse`.

### 4. Protect `appsettings.json`
Restrict file permissions so only the service account and administrators can read the configuration:
```powershell
icacls "C:\path\to\publish\appsettings.json" /inheritance:r /grant "SYSTEM:(R)" /grant "Administrators:(F)"
```
