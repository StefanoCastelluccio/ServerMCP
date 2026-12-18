# HighlightMCP — Quick Start

Get the CAST Highlight MCP server running in **under 5 minutes**.

---

## Step 1 — Prerequisites

Ensure you have:
- **Windows 10/11 or Windows Server 2016+**
- **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** installed
- Your **CAST Highlight credentials** (Bearer token or username/password)
- Your **Domain ID** (visible in the Highlight URL: `…/domain/12345`)

---

## Step 2 — Build the Executable

Open a terminal in the project root and run:

```bat
scripts\build-publish.bat
```

This compiles a self-contained Windows executable into `publish\HighlightMCP.exe`. No .NET runtime is required on the target machine — the executable is portable.

---

## Step 3 — Configure Credentials

Edit `publish\appsettings.json` with your Highlight credentials:

```json
{
  "Urls": "http://0.0.0.0:5050",
  "Highlight": {
    "BaseUrl": "https://rpa.casthighlight.com/Highlight/WS2/",
    "BearerToken": "your-bearer-token-here",
    "CompanyId": 12345,
    "DefaultDomainId": 67890
  }
}
```

**Finding your credentials:**
- **BearerToken**: Highlight UI → top-right menu → *API Token Management* → generate/copy token
- **CompanyId**: visible in the URL `…/company/12345/…`
- **DefaultDomainId**: visible in the URL `…/domain/67890/…`

> **Alternative**: Use Basic auth instead of Bearer token:
> ```json
> "Username": "user@company.com",
> "Password": "yourpassword"
> ```

---

## Step 4 — Test Locally (Optional)

Before installing as a service, test by running directly:

```bat
cd publish
HighlightMCP.exe
```

Open a browser and check: `http://localhost:5050/health`

Expected response:
```json
{"status":"healthy","service":"HighlightMCP","version":"1.0.0"}
```

Press `Ctrl+C` to stop.

---

## Step 5 — Install as Windows Service

Run **as Administrator**:

```bat
scripts\install-service.bat
scripts\start-service.bat
```

Verify the service is running:
```bat
sc query HighlightMCP
```

Expected output includes `STATE: 4 RUNNING`.

---

## Step 6 — Connect Your AI Client

### VS Code (GitHub Copilot)

Merge the following into your VS Code MCP configuration file  
(`%APPDATA%\Code\User\mcp.json`):

```json
{
  "servers": {
    "highlight": {
      "type": "sse",
      "url": "http://localhost:5050/sse",
      "label": "CAST Highlight"
    }
  }
}
```

Reload VS Code. In GitHub Copilot Chat (Agent mode), you should see Highlight tools available.

### Claude Desktop

Merge the following into `%APPDATA%\Claude\claude_desktop_config.json`:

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

Restart Claude Desktop. The Highlight tools will appear in the tools panel.

### Generic Agentic System (LangChain, AutoGen, custom)

Connect to the SSE endpoint:
- **SSE URL**: `http://localhost:5050/sse`
- **Message URL**: `http://localhost:5050/message`
- **Protocol**: MCP over HTTP/SSE (no authentication required on the MCP layer — auth is handled between the service and Highlight)

---

## Step 7 — First Query

In your AI client, try:

```
List all applications in my Highlight domain
```

or

```
What are the top 5 applications with the lowest Software Health score?
```

or

```
Show me the cloud readiness scores for the portfolio and identify migration candidates
```

---

## Service Management

| Action | Command (run as Admin) |
|---|---|
| Start service | `scripts\start-service.bat` |
| Stop service | `scripts\stop-service.bat` |
| Uninstall | `scripts\uninstall-service.bat` |
| View logs | Windows Event Viewer → *Windows Logs* → *Application* → Source: **HighlightMCP** |

---

## Troubleshooting

| Problem | Solution |
|---|---|
| `publish\HighlightMCP.exe` not found | Run `scripts\build-publish.bat` first |
| Service fails to start | Check Event Viewer; verify `appsettings.json` is valid JSON |
| 401 Unauthorized from Highlight API | Check BearerToken / Username/Password in `appsettings.json` |
| Port 5050 already in use | Change `"Urls"` in `appsettings.json` to another port, e.g. `"http://0.0.0.0:5051"` |
| VS Code doesn't see tools | Verify the service is running at `/health`; check `mcp.json` URL matches the configured port |
| Highlight API 404 errors | Verify `BaseUrl` ends with `/Highlight/WS2/` and matches your Highlight instance |
