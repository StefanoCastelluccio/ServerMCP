# VS Code Configuration for CAST Dashboards MCP Server

This guide explains how to use the CAST Dashboards MCP Server within VS Code.

## Prerequisites

1. ✅ VS Code installed
2. ✅ MCP extension installed in VS Code (if available)
3. ✅ CAST Dashboards MCP Server built (`npm run build`)
4. ✅ `config.json` configured with your CAST server details

## Configuration Files

Three configuration files are provided for different use cases:

### 1. Workspace Settings (Recommended)
**File**: `.vscode/settings.json`

This configures the MCP server for the current workspace only.

```json
{
  "mcp.servers": {
    "cast-dashboards": {
      "command": "node",
      "args": ["build/index.js"],
      "cwd": "${workspaceFolder}",
      "env": {
        "NODE_ENV": "production"
      }
    }
  }
}
```

**Usage**: Open the EngineeringMCP folder in VS Code, and the MCP server will be automatically available.

### 2. Global MCP Configuration
**File**: `mcp-config.json` (in project root)

This is a standalone configuration file that can be used with MCP-compatible tools.

```json
{
  "mcpServers": {
    "cast-dashboards": {
      "command": "node",
      "args": ["c:\\Users\\SCS\\OneDrive - CAST\\DEV\\EngineeringMCP\\build\\index.js"],
      "env": {
        "NODE_ENV": "production"
      }
    }
  }
}
```

**Usage**: Reference this file in your global VS Code settings or MCP configuration.

### 3. Alternative Settings
**File**: `.vscode/mcp-settings.json`

Alternative format for some MCP implementations.

## Setup Instructions

### Option A: Workspace Configuration (Easiest)

1. **Open the project in VS Code**:
   ```
   File → Open Folder → Select EngineeringMCP folder
   ```

2. **The configuration is already set** in `.vscode/settings.json`

3. **Reload VS Code** (if needed):
   - Press `Ctrl+Shift+P`
   - Type "Reload Window"
   - Press Enter

4. **Verify the MCP server**:
   - Open Command Palette (`Ctrl+Shift+P`)
   - Look for MCP-related commands
   - The "CAST Dashboards API" server should be available

### Option B: User Settings (Global)

1. **Open User Settings**:
   - Press `Ctrl+,` or `File → Preferences → Settings`
   - Click the "Open Settings (JSON)" icon

2. **Add MCP configuration**:
   ```json
   {
     "mcp.servers": {
       "cast-dashboards": {
         "command": "node",
         "args": [
           "c:\\Users\\SCS\\OneDrive - CAST\\DEV\\EngineeringMCP\\build\\index.js"
         ],
         "env": {
           "NODE_ENV": "production"
         }
       }
     }
   }
   ```

3. **Save and reload** VS Code

## Using the MCP Server in VS Code

### With Copilot Chat or AI Extensions

If you have GitHub Copilot or similar AI extensions with MCP support:

1. **Open Copilot Chat**
2. **Use @ mentions** to reference the MCP tools:
   ```
   @cast-dashboards list all applications in domain AAD
   ```

3. **Example queries**:
   ```
   @cast-dashboards get health results for application 3
   @cast-dashboards show violations for latest snapshot
   @cast-dashboards search for components named Controller
   ```

### With MCP Explorer (if available)

1. Open the MCP Explorer panel
2. Expand "cast-dashboards"
3. Browse available tools (25+ tools)
4. Click on a tool to see its parameters
5. Execute tools directly from the UI

### Manual Testing

You can also test the server manually:

```bash
# In VS Code Terminal
node build/index.js
```

Then interact with it via stdio (for debugging).

## Available Tools

The server exposes 25+ tools in these categories:

### 📁 Domain & Application Structure
- `list_domains` - Get all available domains
- `get_domain_info` - Get domain details
- `list_applications` - List all applications
- `get_application` - Get application details
- `list_snapshots` - List snapshots
- `get_snapshot` - Get snapshot details

### 📊 Health Results & Quality
- `get_health_results` - Get assessment results
- `get_quality_indicators` - Get quality indicators

### 🔍 Engineering Resources
- `get_violations` - Get quality rule violations
- `get_components` - Get code components
- `get_transactions` - Get transaction data
- `get_action_plan` - Get action plan

### ⚙️ Configuration
- `get_configuration` - Get config snapshot
- `get_quality_rules` - Get quality rules
- `get_rule_pattern` - Get rule pattern details

### 🏆 Quality Standards
- `get_quality_standards` - Get CISQ, OWASP, CWE, ISO-5055 mappings

### 🖥️ Server & User
- `get_server_info` - Get server status
- `get_user_info` - Get user info and roles

### 🔎 Search & Reporting
- `search_components` - Search components
- `get_findings_report` - Generate findings report

## Troubleshooting

### MCP Server Not Showing Up

**Check if built**:
```bash
# In VS Code Terminal
npm run build
# Verify build/index.js exists
dir build
```

**Check configuration**:
- Verify `.vscode/settings.json` exists
- Check that paths are correct (use double backslashes on Windows)
- Verify `config.json` has correct CAST server settings

**Check VS Code output**:
- Open Output panel (`Ctrl+Shift+U`)
- Select "MCP" from dropdown
- Look for error messages

### Authentication Errors

**Verify config.json**:
```json
{
  "baseUrl": "http://your-server:8080/CAST-RESTAPI/rest",
  "username": "your-username",
  "password": "your-password"
}
```

**Test connection manually**:
```bash
# Test if CAST server is accessible
curl http://your-server:8080/CAST-RESTAPI/rest/
```

### Server Crashes

**Check logs**:
1. Open VS Code Developer Tools: `Help → Toggle Developer Tools`
2. Check Console tab for errors
3. Look for Node.js errors

**Run in debug mode**:
```bash
# In VS Code Terminal
npm run dev
# Watch for error messages
```

### Permission Issues

**Ensure Node.js is accessible**:
```bash
node --version
# Should show v18+ or v20+
```

**Check file permissions**:
- Ensure you can read `config.json`
- Ensure `build/index.js` exists and is readable

## Advanced Configuration

### Using Different Config Files

Create environment-specific configs:

```json
// .vscode/settings.json
{
  "mcp.servers": {
    "cast-dashboards-dev": {
      "command": "node",
      "args": ["build/index.js"],
      "cwd": "${workspaceFolder}",
      "env": {
        "NODE_ENV": "development",
        "CONFIG_FILE": "config.dev.json"
      }
    },
    "cast-dashboards-prod": {
      "command": "node",
      "args": ["build/index.js"],
      "cwd": "${workspaceFolder}",
      "env": {
        "NODE_ENV": "production",
        "CONFIG_FILE": "config.prod.json"
      }
    }
  }
}
```

Then modify `src/index.ts` to read from `process.env.CONFIG_FILE`.

### Multiple CAST Instances

Configure multiple servers for different CAST instances:

```json
{
  "mcp.servers": {
    "cast-production": {
      "command": "node",
      "args": ["build/index.js"],
      "env": {
        "CONFIG_FILE": "config.production.json"
      }
    },
    "cast-staging": {
      "command": "node",
      "args": ["build/index.js"],
      "env": {
        "CONFIG_FILE": "config.staging.json"
      }
    }
  }
}
```

### Enable Debug Logging

```json
{
  "mcp.servers": {
    "cast-dashboards": {
      "command": "node",
      "args": ["build/index.js"],
      "env": {
        "NODE_ENV": "development",
        "DEBUG": "*"
      }
    }
  }
}
```

## Integration Examples

### Example 1: Code Review Assistant

Ask Copilot:
```
@cast-dashboards get violations for application X snapshot Y
Filter by severity and show me the top 10 critical issues
```

### Example 2: Quality Metrics Dashboard

```
@cast-dashboards get health results for all applications
Show me applications with TQI < 3.0
```

### Example 3: Technical Debt Analysis

```
@cast-dashboards get action plan summary
Group by priority and estimate effort
```

### Example 4: Security Analysis

```
@cast-dashboards get quality standards for OWASP-2017
Show me applications with security violations
```

## Best Practices

1. **Keep config.json secure**: Don't commit credentials to Git
2. **Use workspace settings**: Different projects can have different configs
3. **Test before enabling**: Run `npm run dev` to verify connectivity
4. **Monitor performance**: Large queries can take time
5. **Use filters**: Most tools support pagination and filtering

## Resources

- **MCP Protocol**: https://modelcontextprotocol.io
- **CAST API Docs**: https://doc.castsoftware.com/export/DASHBOARDS/2.12
- **Project README**: [README.md](README.md)
- **Quick Start**: [QUICKSTART.md](QUICKSTART.md)

## Support

Issues with:
- **VS Code integration**: Check VS Code extension docs
- **MCP Server**: See [README.md](README.md)
- **CAST API**: Consult CAST documentation

---

**Ready to use!** Open the EngineeringMCP folder in VS Code and start querying CAST Dashboards data through your AI assistant.
