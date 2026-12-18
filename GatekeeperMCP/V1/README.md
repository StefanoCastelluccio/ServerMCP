# CAST Dashboards MCP Server

A Model Context Protocol (MCP) server that exposes the CAST Dashboards REST API v2.12 to AI agents and applications. This server provides comprehensive access to CAST's health results, engineering resources, quality metrics, and application structure data.

## Features

- 🔌 **Full API Coverage**: Access to all major CAST Dashboards REST API endpoints
- 🔐 **Secure Authentication**: API-key based or username/password authentication
- 🪟 **Windows Service**: Runs as a background Windows service
- 📊 **Comprehensive Tools**: 25+ tools covering domains, applications, snapshots, violations, quality metrics, and more
- 🎯 **Quality Intelligence**: Access health factors, business criteria, technical criteria, quality rules, and standards
- 🔍 **Search & Reporting**: Component search and detailed findings reports
- ⚙️ **Configurable**: JSON-based configuration for easy setup

## Architecture

```
┌─────────────────────────────────┐
│   AI Agent / Application        │
├─────────────────────────────────┤
│   Model Context Protocol (MCP)  │
├─────────────────────────────────┤
│   CAST Dashboards MCP Server    │
│   ├── Domain & App Structure    │
│   ├── Health Results            │
│   ├── Engineering Resources     │
│   ├── Quality Configuration     │
│   └── Search & Reporting        │
├─────────────────────────────────┤
│   CAST Dashboards REST API      │
│   (v2.12)                        │
└─────────────────────────────────┘
```

## Prerequisites

- Node.js 18+ (with ES modules support)
- Windows OS (for service installation)
- CAST Dashboards 2.12+ with REST API enabled
- Network access to CAST Dashboards server
- Administrator privileges (for Windows service installation)

## Installation

1. **Clone or create the project**:
```bash
cd c:\Users\SCS\OneDrive - CAST\DEV\EngineeringMCP
```

2. **Install dependencies**:
```bash
npm install
```

3. **Configure the server**:
Edit `config.json` with your CAST Dashboards settings:

```json
{
  "baseUrl": "http://your-cast-server:8080/CAST-RESTAPI/rest",
  "apiKey": "your-api-key-here",
  "username": "your-username",
  "password": "your-password",
  "domains": {
    "default": "AAD"
  },
  "server": {
    "name": "CAST Dashboards MCP Server",
    "description": "Provides access to CAST Dashboards REST API",
    "maxRetries": 3,
    "timeout": 30000
  }
}
```

**Authentication Options**:
- Use `apiKey` for API key authentication (recommended)
- Or use `username` and `password` for basic authentication

4. **Build the project**:
```bash
npm run build
```

## Usage

### Development Mode

Run the server in development mode (with hot reload):
```bash
npm run dev
```

### Production Mode

Run the server directly:
```bash
npm start
```

### Windows Service Installation

**Install as Windows Service** (requires Administrator):
```bash
npm run install-service
```

The service will:
- Run automatically on system startup
- Restart automatically if it crashes
- Run in the background
- Log to Windows Event Viewer

**Manage the service**:
```bash
# Uninstall the service
npm run uninstall-service

# Start/stop/restart (using service-installer.js)
node service-installer.js start
node service-installer.js stop
node service-installer.js restart
```

**Check service status**:
- Open Windows Services (`services.msc`)
- Look for "CASTDashboardsMCPServer"

## Available Tools

### Domain & Application Structure

- **list_domains**: Get all available domains
- **get_domain_info**: Get domain details
- **list_applications**: List all applications
- **get_application**: Get application details
- **list_snapshots**: List application snapshots
- **get_snapshot**: Get snapshot details

### Health Results & Quality Metrics

- **get_health_results**: Get assessment results with quality indicators and sizing measures
- **get_quality_indicators**: Get quality indicators (business/technical criteria)

### Engineering Resources

- **get_violations**: Get quality rule violations with filtering
- **get_components**: Get code components filtered by health factor
- **get_transactions**: Get transaction data
- **get_action_plan**: Get action plan summary

### Quality Model Configuration

- **get_configuration**: Get configuration snapshot
- **get_quality_rules**: Get quality rules configuration
- **get_rule_pattern**: Get rule pattern details (rationale, remediation, samples)

### Quality Standards

- **get_quality_standards**: Get quality standard mappings (CISQ, OWASP, CWE, ISO-5055)

### Server & User Management

- **get_server_info**: Get server status and license info
- **get_user_info**: Get current user info and roles

### Search & Reporting

- **search_components**: Search components by name
- **get_findings_report**: Generate detailed findings report

## Tool Usage Examples

### Example 1: Get All Applications
```json
{
  "tool": "list_applications",
  "arguments": {
    "domain": "AAD"
  }
}
```

### Example 2: Get Health Results
```json
{
  "tool": "get_health_results",
  "arguments": {
    "domain": "AAD",
    "applicationId": "3",
    "snapshotId": "8",
    "qualityIndicators": "business-criteria",
    "select": "evolutionSummary"
  }
}
```

### Example 3: Get Violations
```json
{
  "tool": "get_violations",
  "arguments": {
    "domain": "AED",
    "applicationId": "6",
    "snapshotId": "5",
    "technologies": "JEE",
    "status": "added",
    "startRow": 1,
    "nbRows": 50
  }
}
```

### Example 4: Search Components
```json
{
  "tool": "search_components",
  "arguments": {
    "domain": "AED",
    "applicationId": "6",
    "snapshotId": "5",
    "word": "Controller",
    "mode": "term"
  }
}
```

### Example 5: Get Quality Standards
```json
{
  "tool": "get_quality_standards",
  "arguments": {
    "domain": "AAD",
    "category": "OWASP-2017"
  }
}
```

## API Coverage

This MCP server implements tools for the following CAST Dashboards REST API resource groups:

### Application Structure Resources
- Domains, Systems, Applications
- Modules, Snapshots
- Technologies, Tags, Categories

### Health Results Resources
- Assessment Results
- Quality Indicators (Business & Technical Criteria)
- Sizing Measures (Technical Size, Functional Weight, Violations)
- Background Facts
- Quality Standards

### Engineering Resources
- Violations
- Components
- Transactions
- Action Plan
- Exclusions
- Findings & Diagnosis

### Quality and Sizing Model Resources
- Configuration Snapshots
- Quality Rules & Distributions
- Rule Patterns
- Thresholds & Parameters

### Server Services
- Server Information
- License Management
- User Management
- Domain Bindings

## Configuration Reference

### config.json Structure

```json
{
  "baseUrl": "string",          // CAST REST API base URL
  "apiKey": "string",            // Optional: API key for authentication
  "username": "string",          // Optional: Username for basic auth
  "password": "string",          // Optional: Password for basic auth
  "domains": {
    "default": "string"          // Default domain name
  },
  "server": {
    "name": "string",            // Server display name
    "description": "string",     // Server description
    "maxRetries": number,        // Max retry attempts for failed requests
    "timeout": number            // Request timeout in milliseconds
  }
}
```

## Error Handling

The server provides detailed error messages for:
- Network errors (connection failures, timeouts)
- API errors (4xx, 5xx status codes)
- Authentication errors (401, 403)
- Invalid parameters
- Missing configuration

All errors are returned in a structured format with the error type and details.

## Security Considerations

1. **Credential Storage**: Store `config.json` securely with restricted file permissions
2. **API Keys**: Use API keys instead of username/password when possible
3. **Network Security**: Use HTTPS for the CAST REST API connection
4. **Service Account**: Run the Windows service under a dedicated service account
5. **Access Control**: Configure CAST Dashboards role-based access control

## Troubleshooting

### Service Won't Start
- Check Windows Event Viewer for error logs
- Verify `config.json` has correct settings
- Ensure Node.js is installed and accessible
- Run as Administrator

### Authentication Failures
- Verify credentials in `config.json`
- Check CAST Dashboards user permissions
- Ensure the user has appropriate roles (QUALITY_MANAGER, etc.)

### Connection Errors
- Verify `baseUrl` in `config.json`
- Check network connectivity to CAST server
- Ensure CAST Dashboards REST API is enabled
- Check firewall settings

### No Data Returned
- Verify the domain name is correct
- Check if snapshots exist for the application
- Ensure user has access to the requested resources

## Development

### Project Structure
```
EngineeringMCP/
├── src/
│   └── index.ts              # Main MCP server implementation
├── build/                     # Compiled JavaScript (generated)
├── config.json               # Configuration file
├── service-installer.js      # Windows service installer
├── package.json              # Node.js dependencies
├── tsconfig.json            # TypeScript configuration
└── README.md                # This file
```

### Building from Source
```bash
npm run build
```

### Testing
```bash
# Test in development mode
npm run dev

# Test specific tool (using MCP inspector or compatible client)
```

## API Documentation

Full CAST Dashboards REST API documentation:
https://doc.castsoftware.com/export/DASHBOARDS/2.12

Key API sections:
- Application Structure Resources
- Health Results Resources  
- Engineering Resources
- Quality and Sizing Model Resources
- Server Services
- User Session Services

## License

MIT License - See LICENSE file for details

## Support

For issues related to:
- **MCP Server**: Create an issue in this repository
- **CAST Dashboards API**: Consult CAST documentation or support
- **MCP Protocol**: See https://modelcontextprotocol.io

## Version History

- **1.0.0** (2026-01-30)
  - Initial release
  - Full support for CAST Dashboards REST API v2.12
  - 25+ tools covering all major endpoints
  - Windows service support
  - API-key authentication

## Contributing

Contributions are welcome! Please:
1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## Acknowledgments

- Built on the Model Context Protocol (MCP) SDK
- Designed for CAST Dashboards REST API v2.12
- Uses node-windows for Windows service management
