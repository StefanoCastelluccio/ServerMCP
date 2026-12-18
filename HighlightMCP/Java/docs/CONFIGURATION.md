# Server configuration reference

Configuration is standard Spring Boot. Highest priority first:

1. command-line arguments (`--highlight.token=...`)
2. environment variables (`HIGHLIGHT_TOKEN`, `SERVER_PORT`, ...) — the *machine* environment for a Windows service
3. **`config\application.yml`** next to the jar (the one you edit; read from the service working directory)
4. defaults embedded in the jar

After any change run `restart.bat`.

## Highlight connection

| Property | Env variable | Default | Description |
|---|---|---|---|
| `highlight.base-url` | `HIGHLIGHT_BASE_URL` | `https://rpa.casthighlight.com/WS2` | Root of the REST API. May contain the `{domain}` placeholder, e.g. `https://{domain}.casthighlight.com/WS2`: it is replaced at each call with the value of the `domain` HTTP header sent by the MCP client (see below). Change for a dedicated or on-premise instance. (The Swagger page advertises `/Highlight/WS2`; the public SaaS answers on `/WS2`.) |
| `highlight.token` | `HIGHLIGHT_TOKEN` | – | Highlight user token, sent as `Authorization: Bearer <token>`. **Preferred.** |
| `highlight.username` / `highlight.password` | `HIGHLIGHT_USERNAME` / `HIGHLIGHT_PASSWORD` | – | Basic authentication, used only when no token is set. |
| `highlight.spec-url` | `HIGHLIGHT_SPEC_URL` | `https://rpa.casthighlight.com/api-doc/swagger.json` | Swagger document used by `highlight_search_api` / `describe` / `call`. |
| `highlight.spec-file` | `HIGHLIGHT_SPEC_FILE` | – | Local copy of the swagger file (air-gapped hosts). Takes precedence over `spec-url`. |
| `highlight.connect-timeout-seconds` | | 15 | |
| `highlight.request-timeout-seconds` | | 120 | Large portfolios can take a while. |
| `highlight.proxy-host` / `highlight.proxy-port` | `HIGHLIGHT_PROXY_HOST` / `HIGHLIGHT_PROXY_PORT` | – | Outbound HTTP proxy to reach Highlight. |
| `highlight.max-response-chars` | `HIGHLIGHT_MAX_RESPONSE_CHARS` | 60000 | Answers longer than this are truncated with a hint to narrow the request (protects the model context). |

Credentials live **only on the server**. MCP clients never see the Highlight token; they authenticate to the MCP
server (see below). Use a Highlight user whose permissions match what agents may see.

### The `{domain}` placeholder

When `highlight.base-url` is `https://{domain}.casthighlight.com/WS2`, each MCP client selects its Highlight domain by
sending the HTTP header

```
domain: acme            ->  https://acme.casthighlight.com/WS2
```

on its requests to `/mcp` (all client examples in `examples\` and in CLIENT-CONFIGURATION.md already do). Rules:

* The header name is case-insensitive; the value must be a single host label (letters, digits, `-`, max 63 characters),
  so a client cannot redirect the server to another host or path.
* If the placeholder is present and the header is missing or invalid, tools return a JSON error explaining it; no call is made.
* Without the placeholder (fixed URL) the header is ignored.
* The Highlight token configured on the server is sent to the resolved host: use one token valid for every domain agents may select.
* `highlight.spec-url` is not affected by the placeholder.

## Safety switches

| Property | Default | Effect |
|---|---|---|
| `highlight.allow-write` | `false` | Allows `highlight_call_api` to use POST / PUT / PATCH (create applications, tags, surveys, ...). The 47 curated tools never modify data (a few use POST only to *query*). |
| `highlight.allow-delete` | `false` | Additionally allows DELETE (needs `allow-write`). |

`highlight_call_api` only accepts method/path pairs that exist in the Swagger document: an agent cannot reach arbitrary URLs.

## MCP endpoint & network

| Property | Default | Description |
|---|---|---|
| `server.port` | `8765` | HTTP port. |
| `server.address` | `127.0.0.1` | Bind address. `0.0.0.0` exposes the server on all interfaces — then set an API key and a firewall rule. |
| `spring.ai.mcp.server.streamable-http.mcp-endpoint` | `/mcp` | Path of the MCP endpoint. |
| `spring.ai.mcp.server.protocol` | `STREAMABLE` | Streamable HTTP (current MCP transport). |
| `spring.ai.mcp.server.name` / `version` | `highlight` / `1.0.0` | Identity announced to clients. |

Health: `GET /actuator/health` (always open, no details).

## Securing the MCP endpoint

| Property | Description |
|---|---|
| `highlight.security.api-key` | When set, every request to the MCP endpoint must carry the key as `Authorization: Bearer <key>` **or** `X-API-Key: <key>`; otherwise HTTP 401. Generate one with `[Convert]::ToBase64String((1..32 \| % {Get-Random -Max 256}))`. |
| `highlight.security.allowed-origins` | Extra browser `Origin` values accepted. Requests carrying an `Origin` header (browsers) must come from `localhost` / `127.0.0.1` or be listed here — the DNS-rebinding protection required by the MCP specification. Non-browser agents send no `Origin` and are unaffected. |

Recommended setups:

* **Single workstation** (default): bind `127.0.0.1`, no key needed.
* **Shared server inside the company network**: bind `0.0.0.0`, set an API key, restrict the port with Windows Firewall
  to the agent hosts, and put TLS in front (see below).

### TLS

The server speaks plain HTTP. For remote access terminate TLS in a reverse proxy (IIS ARR, nginx, Caddy, Traefik) and
publish `https://mcp.company.com/mcp`. Alternatively enable TLS in Spring Boot with a PKCS12 keystore:

```yaml
server:
  ssl:
    enabled: true
    key-store: file:C:/highlight-mcp-server/config/keystore.p12
    key-store-password: changeit
    key-store-type: PKCS12
```

If you proxy SSE/streamable responses, disable response buffering for `/mcp`.

## Logging

* `logs\highlight-mcp-server.log` — application log, 10 MB × 14 files (`HIGHLIGHT_MCP_LOG_DIR` relocates it).
* `logs\highlight-mcp-service.out.log` / `.err.log` — console output captured by the service wrapper.

For verbose diagnostics set `logging.level.com.castsoftware.highlight: DEBUG` (logs every Highlight call, never secrets).

## Service wrapper (`highlight-mcp-service.xml`)

Generated by `install.bat` from `highlight-mcp-service.xml.template`: JVM options `-Xms128m -Xmx512m`, automatic delayed start,
restart on failure after 10 s / 30 s / 60 s. Edit the **template**, then `uninstall.bat` + `install.bat`, to change heap size or JVM flags.
