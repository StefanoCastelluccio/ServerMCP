# VS Code Setup - CAST Dashboards MCP Server

This guide explains how to run and consume the server from VS Code after migration to HTTP transport.

## Important Change

The server is now HTTP-based and service-friendly.

- It does not use stdio transport anymore.
- MCP clients must connect to the HTTP MCP endpoint.

Default endpoint:

- `http://127.0.0.1:3100/mcp`

Health endpoint:

- `http://127.0.0.1:3100/health`

## Prerequisites

- VS Code
- Node.js 18+
- Project built (`npm run build`)
- `configuration.conf` configured (or `config.json` fallback)

## Configuration Priority

Runtime loads configuration in this order:

1. `configuration.conf`
2. `config.json`

## Start Server from VS Code Terminal

```bash
cd "c:\Users\SCS\OneDrive - CAST\DEV\GatekeeperMCP"
npm run build
npm start
```

Validate:

```bash
Invoke-RestMethod -Uri "http://127.0.0.1:3100/health" | ConvertTo-Json -Depth 5
```

## Connect an MCP Client

Configure your MCP client/tool to use Streamable HTTP and point it to:

- URL: `http://127.0.0.1:3100/mcp`

Note: exact config keys depend on the specific VS Code extension/client implementation.

Pre-built client variants are available in `mcp-config.json`:

- `variants.vscode`
- `variants.antigravity`
- `variants.claude` (HTTP + stdio fallback)

## Optional: Run as Windows Service

Use an Administrator terminal:

```bash
npm run install-service
```

Management:

```bash
npm run uninstall-service
node service-installer.js start
node service-installer.js stop
node service-installer.js restart
```

## Logging in VS Code Workflow

All runtime logs are written to local `log/` folder (startup/install location):

- `log/server.log` (application)
- additional wrapper/service logs in `log/`

Check logs quickly:

```bash
Get-Content .\log\server.log -Tail 50
```

## Typical VS Code Flow

1. Open folder `GatekeeperMCP`
2. Run `npm run build`
3. Run `npm start`
4. Verify `/health`
5. Point MCP client to `/mcp`
6. Troubleshoot using `log/server.log`

## Troubleshooting

### Client cannot connect to MCP

- Confirm server process is running
- Confirm URL matches configured host/port/path
- Test `/health` first

### Service installed but not running

- Rebuild project: `npm run build`
- Reinstall service as Administrator
- Review all files in `log/`

### CAST authentication errors

- Verify `configuration.conf` credentials/API key (or `config.json` fallback)
- Verify CAST permissions
- Validate CAST REST URL

## References

- Project overview: `README.md`
- Fast setup: `QUICKSTART.md`
- Installer package guide: `tools/README-INSTALLER.md`
- MCP docs: https://modelcontextprotocol.io
- CAST REST API docs: https://doc.castsoftware.com/export/DASHBOARDS/2.12
