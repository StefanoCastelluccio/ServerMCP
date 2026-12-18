# Quick Start Guide - CAST Dashboards MCP Server

## Setup (5 minutes)

### 1. Install Dependencies
```bash
cd "c:\Users\SCS\OneDrive - CAST\DEV\EngineeringMCP"
npm install
```

### 2. Configure
Edit `config.json`:
```json
{
  "baseUrl": "http://your-cast-server:8080/CAST-RESTAPI/rest",
  "username": "your-username",
  "password": "your-password",
  "domains": {
    "default": "AAD"
  }
}
```

### 3. Build
```bash
npm run build
```

### 4. Test
```bash
npm run dev
```

## Install as Windows Service

**Run as Administrator:**
```bash
npm run install-service
```

The service will start automatically and run in the background.

## Verify Installation

Check Windows Services:
- Press `Win + R`
- Type `services.msc`
- Look for "CASTDashboardsMCPServer"
- Status should be "Running"

## Common Commands

```bash
# Development mode (with console output)
npm run dev

# Production mode (direct run)
npm start

# Build after code changes
npm run build

# Uninstall service
npm run uninstall-service
```

## Test Tools

Once running, the server exposes 25+ tools via MCP. Example tools:

1. **list_domains** - See available databases
2. **list_applications** - Get all applications
3. **get_health_results** - Get quality metrics
4. **get_violations** - Get code violations
5. **search_components** - Find code components

## Troubleshooting

**Service won't start:**
- Check Event Viewer: `eventvwr.msc`
- Look in: Windows Logs → Application
- Filter by source: "CASTDashboardsMCPServer"

**Can't connect to CAST:**
- Verify `baseUrl` in config.json
- Test URL in browser: `http://your-server:8080/CAST-RESTAPI/rest/`
- Check credentials

**Permission errors:**
- Run command prompt as Administrator
- Check file permissions on project folder

## Next Steps

1. Configure your AI agent to connect to this MCP server
2. Use the tools to query CAST Dashboards data
3. See README.md for full tool documentation

## Support

- Full docs: See README.md
- CAST API docs: https://doc.castsoftware.com/export/DASHBOARDS/2.12
- MCP docs: https://modelcontextprotocol.io
