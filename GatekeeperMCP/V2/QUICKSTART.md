# Quick Start - CAST Dashboards MCP Server

## 1) Install

```bash
cd "c:\Users\SCS\OneDrive - CAST\DEV\GatekeeperMCP"
npm install
```

## 2) Configure

Edit `configuration.conf` (preferred). If this file is missing, the server uses `config.json`.

Set at least:

- `baseUrl`
- authentication (`apiKey` or `username/password`)
- `server.version`
- HTTP bind (`http.host`, `http.port`, `http.path`)

Minimal `configuration.conf` example:

```conf
baseUrl=http://your-cast-server:8080/CAST-RESTAPI/rest
apiKey=
username=your-username
password=your-password

domains.default=AAD

server.name=CAST Dashboards MCP Server
server.description=Provides access to CAST Dashboards REST API
server.version=1.0.0
server.maxRetries=3
server.timeout=30000

http.host=127.0.0.1
http.port=3100
http.path=/mcp
```

Alternative `config.json` example:

```json
{
  "baseUrl": "http://your-cast-server:8080/CAST-RESTAPI/rest",
  "apiKey": "",
  "username": "your-username",
  "password": "your-password",
  "domains": { "default": "AAD" },
  "server": {
    "name": "CAST Dashboards MCP Server",
    "description": "Provides access to CAST Dashboards REST API",
    "version": "1.0.0",
    "maxRetries": 3,
    "timeout": 30000
  },
  "http": {
    "host": "127.0.0.1",
    "port": 3100,
    "path": "/mcp"
  }
}
```

## 3) Build

```bash
npm run build
```

## 4) Run and Validate

Run server:

```bash
npm start
```

Check health:

```bash
Invoke-RestMethod -Uri "http://127.0.0.1:3100/health" | ConvertTo-Json -Depth 5
```

Expected fields:

- `status: ok`
- `name`
- `version`

## 5) Verify Logs

The server creates `log/` automatically in startup folder.

Check application log:

```bash
Get-Content .\log\server.log -Tail 20
```

At startup you should see a line containing version, for example:

```text
CAST Dashboards MCP Server v1.0.0 listening on http://127.0.0.1:3100/mcp
```

## 6) Install as Windows Service (Optional)

Open terminal as Administrator:

```bash
npm run install-service
```

Service management:

```bash
npm run uninstall-service
node service-installer.js start
node service-installer.js stop
node service-installer.js restart
```

Check service in `services.msc`:

- Display name: `CASTDashboardsMCPServer`

## Common Commands

```bash
npm run build
npm run dev
npm start
npm run install-service
npm run uninstall-service
npm run package-install
```

## 7) Create Installation Package (Optional)

```bash
npm run package-install
```

Generated artifacts:

- `dist/GatekeeperMCP-install.zip`
- `dist/GatekeeperMCP-install/`

## 8) Upgrade from previous version

If you are upgrading from the old stdio-based release:

1. Move your settings to `configuration.conf` (preferred).
2. Verify `http.host`, `http.port`, `http.path` and `server.version`.
3. Rebuild the project:

```bash
npm run build
```

4. If running as Windows service, reinstall it:

```bash
npm run uninstall-service
npm run install-service
```

5. Validate:
  - health endpoint `/health`
  - startup log line with version in `log/server.log`

## Quick Troubleshooting

- Service stops immediately:
  - run `npm run build`
  - verify `configuration.conf` (or `config.json` if conf is absent)
  - inspect `log/server.log`
  - inspect other files in `log/`
- CAST connection error:
  - verify `baseUrl`
  - verify credentials/API key
  - test REST endpoint directly
- MCP client cannot connect:
  - ensure server is running
  - target configured MCP URL `http://<host>:<port><path>`
