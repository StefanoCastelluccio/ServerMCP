# Operations guide

## Deployment layout

```
C:\highlight-mcp-server\
  highlight-mcp-server.jar             application
  highlight-mcp-service.exe            WinSW service host (downloaded/copied by install.bat)
  highlight-mcp-service.xml            generated service definition
  highlight-mcp-service.xml.template   edit this to change JVM options
  install.bat  start.bat  stop.bat  restart.bat  status.bat  uninstall.bat
  config\application.yml               your settings (token, port, api key, ...)
  logs\                                application + service logs
  docs\  examples\
```

Run the service under a dedicated low-privilege account if you can (`services.msc` → *Highlight MCP Server* → *Log On*),
and restrict read access of `config\application.yml` (it contains the Highlight token):

```bat
icacls config\application.yml /inheritance:r /grant:r "SYSTEM:(R)" "Administrators:(F)"
```

## Service scripts

| Script | What it does | Notes |
|---|---|---|
| `install.bat [/nostart]` | checks admin rights + Java 25+, obtains WinSW, creates `config\`/`logs\`, generates the service XML, registers the service (automatic, delayed start, restart on failure), starts it | Offline hosts: place `WinSW-x64.exe` next to the script and rename it `winsw.exe` first. |
| `start.bat` | starts the service and waits for `/actuator/health` on port 8765 | If you changed the port, the health wait just warns. |
| `stop.bat` | stops the service | |
| `restart.bat` | stop + start | Use after editing `config\application.yml`. |
| `status.bat` | service state + HTTP health | No admin rights needed for the HTTP part. |
| `uninstall.bat` | stops and removes the service, keeps files | |
| `build.bat` | `mvn clean package` (developer machines) | |

All scripts need an **elevated** command prompt except `status.bat`.

## Upgrade

1. `stop.bat`
2. replace `highlight-mcp-server.jar` with the new one (keep `config\`)
3. `start.bat`

Changing JVM options or the service id: edit the template, then `uninstall.bat` and `install.bat`.

## Running without the service (diagnostics)

```bat
java -jar highlight-mcp-server.jar --highlight.token=XXXX --logging.level.com.castsoftware.highlight=DEBUG
```

Stop the service first if both use port 8765.

## Troubleshooting

| Problem | Check |
|---|---|
| `install.bat`: "Java 25 or later was not found" | Install a JRE 25+; set `JAVA_HOME` (machine scope) or add `java.exe` to the system `PATH`, open a new prompt. |
| `install.bat`: WinSW download fails | Proxy/firewall to github.com. Download `WinSW-x64.exe` (v2.12.0) manually, save as `winsw.exe` beside the scripts, rerun. |
| Service starts then stops | Read `logs\highlight-mcp-service.err.log` / `.out.log`. Typical: port 8765 already used (`netstat -ano \| findstr 8765`) or invalid YAML (tabs instead of spaces). |
| Health is UP but tools fail with 401 | Highlight token invalid/expired: update `highlight.token`, `restart.bat`. |
| Tools return "has no 'domain' HTTP header" / "Invalid 'domain' header value" | `highlight.base-url` contains `{domain}` but the MCP client does not send the `domain` header (or sends an invalid value: only letters, digits and `-`). Add `domain: <your-highlight-domain>` to the client headers (see CLIENT-CONFIGURATION.md). |
| Tools fail with timeouts | Increase `highlight.request-timeout-seconds`; check `highlight.proxy-*`. |
| `highlight_search_api` says it cannot load the specification | The host cannot reach `highlight.spec-url`. Save `swagger.json` locally and set `highlight.spec-file`. Curated tools are not affected. |
| Remote agent cannot connect | `server.address: 0.0.0.0`, Windows Firewall inbound rule for the port, and an API key. |

## Security checklist

* Keep `server.address: 127.0.0.1` unless remote access is needed.
* Remote access ⇒ API key + TLS (reverse proxy) + firewall scope.
* Leave `allow-write` / `allow-delete` at `false` unless an agent must modify Highlight; use a Highlight account with the least privileges needed.
* Treat tool output as untrusted data in your agent: project names, tags, descriptions come from Highlight users and could contain prompt-injection text.
* Rotate the Highlight token and the MCP API key periodically.

## Development

```bat
mvn -B clean package                 :: unit tests + jar + dist zip
java -jar target\highlight-mcp-server.jar --highlight.token=XXXX
npx @modelcontextprotocol/inspector  :: interactive test at http://127.0.0.1:8765/mcp
```

Adding a curated tool = one annotated method in `HighlightTools`:

```java
@Tool(name = "highlight_my_tool", description = "What it does and when to use it")
public String myTool(@ToolParam(description = "Domain ID") Long domainId) {
    return c.get("/domains/{domainId}/something", map("domainId", domainId), null);
}
```

Regenerate the catalogue in `docs/TOOLS.md` accordingly. The 185 operations of the API are reachable without code through the generic tools.
