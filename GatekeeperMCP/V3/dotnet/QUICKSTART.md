# Quick Start

Get the CAST Gatekeeper MCP Server running in 5 minutes.

---

## Prerequisites

- Windows 10 / 11 / Server 2019+
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8) installed
- Access to a CAST Dashboards REST API endpoint
- Administrator account

---

## Step 1 — Configure

Edit **`configuration.conf`** in this folder:

```conf
# Mandatory: your CAST Dashboards REST API endpoint
baseUrl=http://your-cast-server:8080/CAST-RESTAPI/rest

# Authentication (pick one)
apiKey=your-api-key
# --- OR ---
# username=admin
# password=secret
```

Leave everything else at its default for a typical setup.

---

## Step 2 — Build

Double-click **`build.bat`** (or run it in a terminal):

```bat
build.bat
```

Output is written to `publish\`. This step also copies `configuration.conf` there.

> First build downloads NuGet packages (~200 MB). Subsequent builds are fast.

---

## Step 3 — Test interactively (optional but recommended)

```bat
publish\castgatekeeper-mcp.exe
```

You should see:

```
[HH:mm:ss INF] CAST Gatekeeper MCP v2.0.0
[HH:mm:ss INF] MCP  : http://127.0.0.1:3100/mcp
[HH:mm:ss INF] Health: http://127.0.0.1:3100/health
```

Open a browser or `curl` the health endpoint:

```
http://127.0.0.1:3100/health
```

Expected response:

```json
{ "status": "ok", "name": "CAST Gatekeeper MCP", "version": "2.0.0", "timestamp": "..." }
```

Press `Ctrl+C` to stop.

---

## Step 4 — Install as Windows Service

Right-click **`install.bat`** → **Run as administrator**:

```bat
install.bat
```

The service is created, configured for automatic start, and started immediately.

Verify:

```bat
sc query CastGatekeeperMcp
```

---

## Step 5 — Connect your MCP client

Add this to your MCP client configuration (Claude Desktop, VS Code Copilot, etc.):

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

## Service Management Cheat Sheet

| Action | Command (run as Administrator) |
|---|---|
| Install & start | `install.bat` |
| Stop | `stop.bat` |
| Start | `start.bat` |
| Uninstall | `uninstall.bat` |
| Check status | `sc query CastGatekeeperMcp` |

---

## Logs

```
publish\log\server-YYYYMMDD.log
```

Check here first if anything does not work as expected.

---

## Changing Configuration

1. Edit `publish\configuration.conf`
2. Restart the service:

```bat
stop.bat
start.bat
```

> No rebuild required — the `.conf` file is read at startup.

---

See **README.md** for the full tool reference and troubleshooting guide.
