# Quick start

Goal: Highlight MCP server running as a Windows service and answering an agent, in about 10 minutes.

## 0. Prerequisites

* Windows 10 / Server 2016 or later, **Administrator** rights.
* **Java 25 or later** (`java -version`). Set `JAVA_HOME` or have `java.exe` on `PATH`.
* A **Highlight user token** (or login/password). In Highlight, generate an API/CLI user token — see
  [Feature Focus: API/CLI User Token Management](https://doc.casthighlight.com/feature-focus-api-cli-user-token-management/).
* Outbound HTTPS to `rpa.casthighlight.com` (and to `github.com` only if `install.bat` has to download the service wrapper).

## 1. Get the package

Either unzip `highlight-mcp-server-1.0.0-dist.zip` (from your build, see README) to e.g. `C:\highlight-mcp-server`,
or build it: `mvn -B clean package`.

## 2. Configure

```bat
cd C:\highlight-mcp-server
copy config\application.yml.example config\application.yml
notepad config\application.yml
```

Minimum edit — your token (and, if `base-url` contains `{domain}`, nothing else on the server side):

```yaml
highlight:
  base-url: https://{domain}.casthighlight.com/WS2   # {domain} comes from the "domain" header sent by each agent
  token: "ta7b2d9x-yo51-7143-2e53-883045073920"   # your Highlight user token
```

Use a fixed URL (e.g. `https://rpa.casthighlight.com/WS2`) if you do not want agents to choose the Highlight domain.

Optional but recommended if the port could be reached by others: set `highlight.security.api-key` to a long random value.

## 3. Install and start the service (elevated prompt)

```bat
install.bat
```

This checks Java, fetches the WinSW service host if needed, registers the service **Highlight MCP Server**
(automatic start, restart on failure) and starts it. Other commands:

| Command | Effect |
|---|---|
| `start.bat` / `stop.bat` / `restart.bat` | control the service |
| `status.bat` | service state + HTTP health |
| `uninstall.bat` | stop and remove the service (files kept) |

## 4. Check it works

```powershell
Invoke-RestMethod http://127.0.0.1:8765/actuator/health          # {"status":"UP"}
powershell -File examples\generic\smoke-test.ps1 -Domain acme    # lists the highlight_* tools
```

Logs: `logs\highlight-mcp-service.out.log` (service console) and `logs\highlight-mcp-server.log` (application).

## 5. Connect an agent

**VS Code** — create `.vscode/mcp.json`:

```json
{
  "servers": {
    "highlight": { "type": "http", "url": "http://127.0.0.1:8765/mcp", "headers": { "domain": "acme" } }
  }
}
```

Open Copilot Chat in *Agent* mode → *Tools* → enable **highlight**.

**Claude Code**:

```bat
claude mcp add --transport http highlight http://127.0.0.1:8765/mcp --header "domain: acme"
```

**Claude Desktop**: add the `mcp-remote` entry from `examples\claude-desktop\claude_desktop_config.json` (set `HIGHLIGHT_DOMAIN`).

The `domain` header carries your Highlight domain (the `acme` in `https://acme.casthighlight.com`) and replaces `{domain}` in `highlight.base-url`.
(If you set an API key, add the `Authorization: Bearer <key>` header — see [CLIENT-CONFIGURATION.md](CLIENT-CONFIGURATION.md).)

## 6. Ask something

> "List the applications of domain 1234 and show the three with the highest technical debt."
> "Which applications in domain 1234 have critical CVEs, and which components cause them?"
> "How cloud-ready is application 5678? Which blockers should we fix first?"

Your domain ID is the company/domain number visible in the Highlight URLs; `highlight_get_company` /
`highlight_get_domain` can confirm it.
