# Connecting agents to the Highlight MCP server

The server speaks **MCP over streamable HTTP** at:

```
http://127.0.0.1:8765/mcp          (default)
```

If `highlight.security.api-key` is configured, every client must send `Authorization: Bearer <key>` (or `X-API-Key: <key>`).
When `highlight.base-url` contains `{domain}` (e.g. `https://{domain}.casthighlight.com/WS2`), every client must also send the
HTTP header `domain: <your-highlight-domain>` (e.g. `domain: acme`); the server substitutes it into the URL on each call.
Ready-to-copy files are in the `examples\` folder of the package.

---

## 1. Generic agentic systems (any MCP-capable client or framework)

### Protocol cheat-sheet

| Item | Value |
|---|---|
| Transport | Streamable HTTP (`POST /mcp`; responses are JSON or `text/event-stream`) |
| Required request headers | `Content-Type: application/json`, `Accept: application/json, text/event-stream` |
| Session | server returns `Mcp-Session-Id` on `initialize`; send it back on later calls |
| Auth (optional) | `Authorization: Bearer <api-key>` or `X-API-Key: <api-key>` |
| Highlight domain | `domain: <domain>` — required when `highlight.base-url` contains `{domain}`; send it on every request |
| Protocol version | `2025-06-18` (older revisions are negotiated down by the server) |

Handshake example with curl:

```bash
curl -i -X POST http://127.0.0.1:8765/mcp \
  -H "Content-Type: application/json" -H "Accept: application/json, text/event-stream" -H "domain: acme" \
  -d '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"curl","version":"1"}}}'
# then: notifications/initialized, tools/list, tools/call (see examples/generic/smoke-test.sh|ps1)
```

Calling a tool:

```json
{"jsonrpc":"2.0","id":3,"method":"tools/call",
 "params":{"name":"highlight_list_applications","arguments":{"domainId":1234,"filters":{"tagIds":[12]}}}}
```

### Generic JSON configuration

Most MCP hosts (Cursor, Windsurf, Cline, Continue, LangChain/LangGraph MCP adapters, OpenAI Agents SDK, Microsoft
Agent Framework, Spring AI clients, …) accept a variation of this shape — adapt key names to the host's documentation
(`url` vs `serverUrl`, `transport` vs `type`: `streamable-http` / `http`):

```json
{
  "mcpServers": {
    "highlight": {
      "transport": "streamable-http",
      "url": "http://127.0.0.1:8765/mcp",
      "headers": { "Authorization": "Bearer REPLACE_WITH_MCP_API_KEY", "domain": "REPLACE_WITH_HIGHLIGHT_DOMAIN" }
    }
  }
}
```

Hosts that only support **stdio** can use the `mcp-remote` bridge (needs Node.js):
`npx -y mcp-remote http://127.0.0.1:8765/mcp --header "Authorization:Bearer <key>" --header "domain:<domain>"`.

Programmatic examples:

```python
# Python – official MCP SDK
from mcp.client.streamable_http import streamablehttp_client
from mcp import ClientSession

async with streamablehttp_client("http://127.0.0.1:8765/mcp",
                                 headers={"Authorization": "Bearer <key>", "domain": "acme"}) as (r, w, _):
    async with ClientSession(r, w) as s:
        await s.initialize()
        print([t.name for t in (await s.list_tools()).tools])
        res = await s.call_tool("highlight_get_domain", {"domainId": 1234})
```

```yaml
# Spring AI MCP client (application.yml)
spring:
  ai:
    mcp:
      client:
        streamable-http:
          connections:
            highlight:
              url: http://127.0.0.1:8765
              endpoint: /mcp
```

Debug interactively with the [MCP Inspector](https://github.com/modelcontextprotocol/inspector):
`npx @modelcontextprotocol/inspector` → transport *Streamable HTTP* → URL `http://127.0.0.1:8765/mcp`.

---

## 2. Visual Studio Code (GitHub Copilot agent mode)

VS Code reads MCP servers from **`.vscode/mcp.json`** (workspace, can be committed) or from the user profile
(command palette → **MCP: Open User Configuration**). The top-level key is `servers` (not `mcpServers`).

### With an API key (recommended when the server is shared)

`examples/vscode/mcp.json`:

```json
{
  "servers": {
    "highlight": {
      "type": "http",
      "url": "http://127.0.0.1:8765/mcp",
      "headers": {
        "Authorization": "Bearer ${input:highlight-mcp-key}",
        "domain": "${input:highlight-domain}"
      }
    }
  },
  "inputs": [
    {
      "type": "promptString",
      "id": "highlight-mcp-key",
      "description": "API key of the Highlight MCP server (highlight.security.api-key)",
      "password": true
    },
    {
      "type": "promptString",
      "id": "highlight-domain",
      "description": "Highlight domain, replaces {domain} in highlight.base-url (e.g. acme)"
    }
  ]
}
```

VS Code prompts once for the key (stored securely — the secret never lands in the file) and for the Highlight domain.

### Local, no key

`examples/vscode/mcp.no-auth.json`:

```json
{
  "servers": {
    "highlight": {
      "type": "http",
      "url": "http://127.0.0.1:8765/mcp",
      "headers": { "domain": "${input:highlight-domain}" }
    }
  },
  "inputs": [
    { "type": "promptString", "id": "highlight-domain", "description": "Highlight domain (e.g. acme)" }
  ]
}
```

### Using it

1. Save the file; VS Code shows **Start** / **Running** above the server entry (or run **MCP: List Servers**).
2. Open Chat, switch to **Agent** mode, click the **Tools** icon and make sure *highlight* is ticked.
3. Ask: *"Using Highlight, list the applications in domain 1234 sorted by technical debt."*

Tips: the server name `highlight` prefixes its tools in the UI; reference one explicitly with `#highlight_list_applications`.
Organisation policy may require *Chat › MCP* to be enabled in settings. Remote server on another host: just replace the URL
(`https://mcp.company.com/mcp`).

---

## 3. Claude

### 3a. Claude Code (CLI / IDE extension) — native HTTP

```bat
claude mcp add --transport http --scope user highlight http://127.0.0.1:8765/mcp ^
       --header "Authorization: Bearer %HIGHLIGHT_MCP_KEY%" --header "domain: %HIGHLIGHT_DOMAIN%"
claude mcp list
```

Without API key, drop the `Authorization` header (keep `domain`). Scopes: `local` (default, this project/you), `project` (shared via `.mcp.json`), `user` (all projects).

Project file `.mcp.json` (`examples/claude-code/.mcp.json`) — `${VAR}` is expanded from the environment, so no secret is committed:

```json
{
  "mcpServers": {
    "highlight": {
      "type": "http",
      "url": "http://127.0.0.1:8765/mcp",
      "headers": { "Authorization": "Bearer ${HIGHLIGHT_MCP_KEY}", "domain": "${HIGHLIGHT_DOMAIN}" }
    }
  }
}
```

Inside Claude Code use `/mcp` to see status and tools.

### 3b. Claude Desktop (Windows) — via `mcp-remote`

Claude Desktop launches local servers over stdio, so a local HTTP server is reached through the `mcp-remote` bridge
(requires Node.js 18+). Edit `%APPDATA%\Claude\claude_desktop_config.json`
(Settings → Developer → *Edit Config*), then **quit and restart** Claude Desktop.

With API key — `examples/claude-desktop/claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "highlight": {
      "command": "npx",
      "args": ["-y", "mcp-remote", "http://127.0.0.1:8765/mcp",
               "--header", "Authorization:${HIGHLIGHT_MCP_AUTH}",
               "--header", "domain:${HIGHLIGHT_DOMAIN}"],
      "env": { "HIGHLIGHT_MCP_AUTH": "Bearer REPLACE_WITH_MCP_API_KEY", "HIGHLIGHT_DOMAIN": "REPLACE_WITH_HIGHLIGHT_DOMAIN" }
    }
  }
}
```

(The header is written without a space after the colon and the value is passed through `env` — a known workaround for
argument-quoting problems with spaces on Windows.) Without API key:

```json
{
  "mcpServers": {
    "highlight": { "command": "npx", "args": ["-y", "mcp-remote", "http://127.0.0.1:8765/mcp", "--header", "domain:${HIGHLIGHT_DOMAIN}"],
                   "env": { "HIGHLIGHT_DOMAIN": "REPLACE_WITH_HIGHLIGHT_DOMAIN" } }
  }
}
```

The hammer/tools icon in the chat box then lists the `highlight_*` tools.

### 3c. Claude.ai / Claude Desktop "custom connectors" (remote servers)

Custom connectors (Settings → Connectors → *Add custom connector*) are called **from Anthropic's cloud**, so the URL must be
a **public HTTPS** address — `127.0.0.1` will not work. Publish the server behind a reverse proxy with a valid certificate
(see CONFIGURATION.md → TLS), enable the API key and, if you filter by IP, allow Anthropic's published egress addresses.
Then add `https://mcp.company.com/mcp` as the connector URL. Team/Enterprise owners may need to enable custom connectors
for the organisation first. Prefer 3a/3b for data that must stay inside the corporate network.

---

## 4. Verifying and troubleshooting a client

| Symptom | Likely cause / fix |
|---|---|
| `401 Unauthorized` | API key configured on the server but not sent, or mismatched. |
| `403 Origin not allowed` | A browser-based client calls from a non-localhost origin: add it to `highlight.security.allowed-origins`. |
| Client "cannot connect" | Service stopped (`status.bat`), wrong port, firewall, or `server.address` still `127.0.0.1` while the client is on another machine. |
| Tools listed but every call returns `status: 401` JSON | The **Highlight** token on the server is missing/expired (`config\application.yml`). |
| `404` from a tool | Wrong `domainId`/`applicationId`, or wrong `highlight.base-url`. |
| Tool returns "has no 'domain' HTTP header" or "Invalid 'domain' header value" | `highlight.base-url` contains `{domain}`: add the `domain: <your-highlight-domain>` header to the client configuration (letters, digits and `-` only). |
| Answer ends with `[TRUNCATED ...]` | Narrow the request with filters or a more specific tool, or raise `highlight.max-response-chars`. |
| Claude Desktop shows the server as failed | Node.js missing from `PATH`; run `npx -y mcp-remote http://127.0.0.1:8765/mcp` by hand to see the error. |
