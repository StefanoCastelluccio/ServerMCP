# Highlight MCP Server

An [MCP (Model Context Protocol)](https://modelcontextprotocol.io) server that exposes the
**CAST Highlight REST API** (`https://rpa.casthighlight.com/api-doc/index.html`) to AI agents, so an assistant
can answer questions about a software portfolio:

| Theme | What agents can ask |
|---|---|
| Technical debt | effort per health factor, top applications to refactor / invest in |
| Software health | top risks (code insights), CWE rules, goal tracking & trends, benchmark |
| Maintenance | scan history of applications, scan processing status/failures |
| Third-party risk | components, versions, CVEs, license risk and license profiles, dependency trees |
| Cloud readiness | cloud patterns, containerization, transferability, target-service recommendations |
| Green coding | energy/carbon estimates, green patterns |
| Agentic readiness | AI opportunities per domain / application |

* **Stack**: Java 25+, Spring Boot 3.5, [Spring AI MCP Server](https://docs.spring.io/spring-ai/reference/api/mcp/mcp-server-boot-starter-docs.html) (streamable HTTP transport).
* **Transport**: direct HTTP — `http://<host>:8765/mcp` (no stdio wrapper, no Node needed for HTTP-capable clients).
* **Runs as a Windows service** (auto start, auto restart on failure) through [WinSW](https://github.com/winsw/winsw);
  `install.bat`, `start.bat`, `stop.bat`, `restart.bat`, `status.bat`, `uninstall.bat` are provided.
* **Safe by default**: listens on `127.0.0.1`, read-only, optional API key, Origin validation, credentials never leave the server.

## Documentation

| Document | Content |
|---|---|
| [docs/QUICKSTART.md](docs/QUICKSTART.md) | From zero to a working agent in 10 minutes |
| [docs/CONFIGURATION.md](docs/CONFIGURATION.md) | Every server setting, credentials, security, proxy, TLS |
| [docs/CLIENT-CONFIGURATION.md](docs/CLIENT-CONFIGURATION.md) | Generic agentic systems, **VS Code (`mcp.json`)**, **Claude** (Code, Desktop, claude.ai) |
| [docs/TOOLS.md](docs/TOOLS.md) | Catalogue of MCP tools and example prompts |
| [docs/OPERATIONS.md](docs/OPERATIONS.md) | Windows service operations, logs, upgrade, troubleshooting, development |

## Architecture

```
 Agent / IDE / Claude ──HTTP (MCP streamable)──►  Highlight MCP Server  ──HTTPS + token──►  Highlight REST API
   POST /mcp                                        (Spring Boot, Windows service)            rpa.casthighlight.com/WS2
                                                    ├─ 47 curated tools  (highlight_*)
                                                    └─ 3 generic tools   (search / describe / call any of the 185 operations)
```

* The Highlight host can be selected per client: when `highlight.base-url` contains `{domain}`
  (e.g. `https://{domain}.casthighlight.com/WS2`) the value comes from the `domain` HTTP header sent by the MCP client.
* The **curated tools** give the model well-named, well-described entry points for the common questions.
* The **generic tools** read the live Swagger document, so every endpoint of the API stays reachable
  (`highlight_search_api` → `highlight_describe_api` → `highlight_call_api`), without declaring 185 tools
  that would flood the model context. Write operations (POST/PUT/PATCH/DELETE) are refused unless the administrator enables them.

## Build

```bat
mvn -B clean package          :: or service\build.bat
```

Produces `target\highlight-mcp-server.jar` (runnable) and `target\highlight-mcp-server-1.0.0-dist.zip`
(jar + service scripts + config template + docs + examples), which is the artefact to deploy on the Windows host.

Requirements: JDK 25+ and Maven 3.9+ to build; a JRE 25+ on the target machine.

## Project layout

```
src/main/java/com/castsoftware/highlight/mcp
  HighlightMcpApplication.java      Spring Boot entry point
  config/   HighlightProperties, McpToolsConfig (+ domain header extraction)
  client/   HighlightClient (HTTP), ApiCatalog (Swagger-driven discovery), DomainContext
  tools/    HighlightTools (curated), HighlightApiTools (generic)
  security/ McpAccessFilter (API key + Origin check)
service/    Windows service scripts + WinSW template
config/     application.yml.example
docs/       documentation
examples/   VS Code, Claude, generic client configs and smoke tests
```
