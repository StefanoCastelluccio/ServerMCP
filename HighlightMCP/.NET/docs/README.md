# HighlightMCP — CAST Highlight MCP Server

> **Model Context Protocol (MCP) server for the [CAST Highlight](https://casthighlight.com) REST API.**  
> Runs as a Windows service, exposes Highlight data as AI tools over HTTP/SSE.

---

## Overview

**HighlightMCP** bridges CAST Highlight — the software asset management platform — with AI assistants and agentic systems that support the [Model Context Protocol](https://modelcontextprotocol.io/).

Once installed, any MCP-compatible client (GitHub Copilot in VS Code, Claude Desktop, custom agents) can directly query your Highlight portfolio using natural language, enabling AI-driven analysis of:

| Capability | Description |
|---|---|
| **Software Health** | Technical debt, code quality scores, CWE violations |
| **Cloud Readiness** | Cloud migration recommendations, containerization blockers |
| **Open-Source Risks** | CVE vulnerabilities, license compliance, OSS component catalog |
| **Green Coding** | Energy efficiency, CO₂ footprint estimation, green anti-patterns |
| **AI Strategy** | Agentic readiness, AI-applicable code patterns, opportunity scoring |
| **Portfolio Management** | Segmentations, goal tracking, benchmark comparisons, campaigns |

---

## Architecture

```
┌─────────────────────┐     MCP/SSE      ┌──────────────────────────┐
│   AI Client         │◄────────────────►│  HighlightMCP Service    │
│  (VS Code Copilot,  │   HTTP port 5050 │  (Windows Service,       │
│   Claude, Agent)    │                  │   .NET 8, ASP.NET Core)  │
└─────────────────────┘                  └────────────┬─────────────┘
                                                      │ HTTPS
                                                      ▼
                                         ┌──────────────────────────┐
                                         │  CAST Highlight REST API │
                                         │  /Highlight/WS2/         │
                                         └──────────────────────────┘
```

### Transport
- **Protocol**: MCP over HTTP with Server-Sent Events (SSE)
- **SSE endpoint**: `GET http://localhost:5050/sse`
- **Message endpoint**: `POST http://localhost:5050/message`
- **Health check**: `GET http://localhost:5050/health`

---

## Prerequisites

| Requirement | Version |
|---|---|
| Windows | 10 / Server 2016 or later |
| .NET SDK | 8.0 (for building) |
| CAST Highlight | Any hosted or on-premise instance |
| Highlight credentials | Bearer token or username/password |

---

## Quick Start

See [QUICKSTART.md](QUICKSTART.md) for a step-by-step guide to get running in under 5 minutes.

---

## Available MCP Tools

### Application Tools
| Tool | Description |
|---|---|
| `GetApplications` | List all applications in a domain |
| `GetApplication` | Get full details of a specific application |
| `GetApplicationResults` | Get all analysis snapshots for an application |
| `GetApplicationSnapshot` | Get full metric details for a specific snapshot |
| `GetApplicationAlerts` | Get top risk alerts for an application |
| `GetApplicationTechnicalDebt` | Get technical debt effort breakdown |
| `GetApplicationThirdParty` | Get OSS components used by an application |
| `GetApplicationVulnerabilities` | Get CVE/vulnerability summary |
| `GetApplicationCloudRecommendation` | Get cloud migration strategy |
| `GetApplicationContainerization` | Get Docker/K8s readiness assessment |
| `GetApplicationTransferability` | Get maintainability/outsourcing score |
| `GetApplicationGoalTracking` | Get quality goal achievement status |
| `GetApplicationTags` | Get categorization tags |
| `GetApplicationKeywords` | Get detected technology keywords |
| `GetApplicationSegmentations` | Get portfolio segment assignments |
| `GetApplicationDependencies` | Get dependency tree |

### Domain & Portfolio Tools
| Tool | Description |
|---|---|
| `GetDomain` | Get domain information |
| `GetAllDomains` | Navigate the domain hierarchy |
| `GetDomainAlerts` | Get top 20 critical alerts in a domain |
| `GetGoalTracking` | Get all goal tracking for a domain |
| `GetGoalTrackingTrend` | Get historical goal tracking evolution |
| `GetGoalTrackingStatus` | Get current value of a specific indicator |
| `GetAllGoalTrackingTypes` | List all trackable indicator types |
| `GetSegmentations` | Get segmentation group definitions |
| `GetSegmentationApplications` | Get all application segment assignments |
| `GetSegmentationStatistics` | Get segment distribution statistics |
| `GetDomainCweRules` | Get CWE violation counts by domain |
| `GetDomainTags` | Get all tags in a domain |
| `GetCompanyInfo` | Get company administration info |
| `GetCampaigns` | Get analysis campaigns |
| `GetDomainLinks` | Get application relationships |

### Cloud Tools
| Tool | Description |
|---|---|
| `GetCloudData` | Get cloud readiness data for a domain |
| `GetCloudContainerization` | Get containerization scores for a domain |
| `GetCloudRequirements` | Get cloud pattern evaluation results |
| `GetCloudTransferability` | Get transferability data via cloud module |
| `GetCloudPatterns` | Get cloud pattern definitions |
| `GetApplicationContainerizationDetails` | Get container blockers for one app |
| `GetApplicationCloudMigrationPlan` | Get migration strategy for one app |

### Component & OSS Tools
| Tool | Description |
|---|---|
| `GetThirdPartyComponents` | Get OSS component catalog |
| `GetComponentCatalog` | Get consolidated component view |
| `GetDomainComponents` | Get all components (OSS + proprietary) |
| `GetComponentTimeline` | Get CVE/license history per component |
| `GetFrameworks` | Get technology framework inventory |
| `GetFrameworkDescriptions` | Get enriched framework metadata |
| `GetLicenses` | Get license catalog |
| `GetLicenseProfiles` | Get license risk profiles |
| `GetHealthPatterns` | Get health pattern definitions |
| `GetApplicationLinks` | Get integration/dependency links |

### Metrics & Benchmark Tools
| Tool | Description |
|---|---|
| `GetBenchmark` | Get industry benchmark metrics |
| `GetBenchmarkAlerts` | Get benchmark alert thresholds |
| `GetCustomMetricsDefinition` | Get custom indicator definitions |
| `GetCustomMetricsAggregated` | Get custom indicator values |
| `GetMetricsTop` | Get top/bottom N apps by any metric |
| `GetSurveyQuestions` | Get survey question definitions |

### Green & AI Strategy Tools
| Tool | Description |
|---|---|
| `GetGreenData` | Get green coding metrics for a domain |
| `GetApplicationGreenMetrics` | Get green metrics for one application |
| `GetGreenRequirements` | Get green pattern evaluation results |
| `GetGreenPatterns` | Get green coding pattern definitions |
| `GetAiOpportunities` | Get AI strategy opportunities by domain |
| `GetApplicationAiOpportunities` | Get AI readiness for one application |
| `GetAiPatterns` | Get AI strategy pattern definitions |

---

## Project Structure

```
HighlightMCP/
├── HighlightMCP.sln
├── src/
│   └── HighlightMCP/
│       ├── HighlightMCP.csproj
│       ├── Program.cs                    # Entry point + DI + MCP registration
│       ├── appsettings.json              # Main configuration
│       ├── appsettings.Development.json  # Dev override
│       ├── Configuration/
│       │   └── HighlightOptions.cs       # Typed configuration class
│       ├── ApiClient/
│       │   └── HighlightApiClient.cs     # Highlight REST API HTTP client
│       └── Tools/
│           ├── ApplicationTools.cs       # Application-level MCP tools
│           ├── DomainTools.cs            # Domain/portfolio MCP tools
│           ├── CloudTools.cs             # Cloud readiness MCP tools
│           ├── ComponentTools.cs         # OSS / frameworks MCP tools
│           ├── MetricsTools.cs           # Metrics / benchmark MCP tools
│           └── GreenAiTools.cs           # Green coding + AI strategy tools
├── scripts/
│   ├── build-publish.bat                 # Build self-contained executable
│   ├── install-service.bat               # Register as Windows service
│   ├── start-service.bat                 # Start the service
│   ├── stop-service.bat                  # Stop the service
│   └── uninstall-service.bat             # Remove the service
├── config/
│   ├── mcp-vscode.json                   # VS Code mcp.json example
│   └── mcp-claude.json                   # Claude Desktop config example
└── docs/
    ├── README.md                         # This file
    ├── QUICKSTART.md                     # 5-minute setup guide
    └── CONFIGURATION.md                  # Full configuration reference
```

---

## Security Considerations

- **Credentials**: Store the `BearerToken` in `appsettings.json` which is kept in the service binary directory. Consider using Windows DPAPI or a secrets manager for production.
- **Network**: By default the server listens on `0.0.0.0:5050`. For production environments where only local AI tools connect, change `Urls` to `http://127.0.0.1:5050` in `appsettings.json`.
- **Firewall**: If exposing to a network, add a firewall rule to restrict access to trusted hosts only.
- **HTTPS**: For remote access, place a reverse proxy (IIS, nginx, Caddy) with TLS in front of the service.

---

## License

This project is provided under the MIT License. CAST Highlight is a commercial product — appropriate licensing is required to use the Highlight REST API.
