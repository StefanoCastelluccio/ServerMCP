# Smoke test of the MCP endpoint from PowerShell (no client needed).
param(
  [string]$Url = "http://127.0.0.1:8765/mcp",
  [string]$ApiKey = "",
  [string]$Domain = ""   # Highlight domain, sent as the "domain" header (needed by tool calls when base-url contains {domain})
)
$headers = @{ "Accept" = "application/json, text/event-stream" }
if ($ApiKey) { $headers["Authorization"] = "Bearer $ApiKey" }
if ($Domain) { $headers["domain"] = $Domain }

$init = @{ jsonrpc = "2.0"; id = 1; method = "initialize"; params = @{
  protocolVersion = "2025-06-18"; capabilities = @{}; clientInfo = @{ name = "smoke-test"; version = "1.0" } } } | ConvertTo-Json -Depth 6
$r = Invoke-WebRequest -UseBasicParsing -Method Post -Uri $Url -Headers $headers -ContentType "application/json" -Body $init
Write-Host "initialize -> HTTP $($r.StatusCode)"
$sid = $r.Headers["Mcp-Session-Id"]
if ($sid) { $headers["Mcp-Session-Id"] = "$sid" }

Invoke-WebRequest -UseBasicParsing -Method Post -Uri $Url -Headers $headers -ContentType "application/json" `
  -Body '{"jsonrpc":"2.0","method":"notifications/initialized"}' | Out-Null

$list = Invoke-WebRequest -UseBasicParsing -Method Post -Uri $Url -Headers $headers -ContentType "application/json" `
  -Body '{"jsonrpc":"2.0","id":2,"method":"tools/list"}'
$names = [regex]::Matches($list.Content, '"name"\s*:\s*"(highlight_[a-z_]+)"') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique
Write-Host "tools/list -> $($names.Count) Highlight tools"
$names | ForEach-Object { Write-Host "  $_" }
