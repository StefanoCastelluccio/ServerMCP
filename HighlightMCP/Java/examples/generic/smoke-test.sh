#!/usr/bin/env bash
# Smoke test with curl. Usage: ./smoke-test.sh [url] [api-key] [domain]
URL="${1:-http://127.0.0.1:8765/mcp}"
AUTH=()
[ -n "$2" ] && AUTH=(-H "Authorization: Bearer $2")
[ -n "$3" ] && AUTH+=(-H "domain: $3")   # Highlight domain replacing {domain} in highlight.base-url
H=(-H "Content-Type: application/json" -H "Accept: application/json, text/event-stream")

SID=$(curl -si -X POST "$URL" "${H[@]}" "${AUTH[@]}" -d '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"curl","version":"1"}}}' \
  | tee /dev/stderr | grep -i '^mcp-session-id:' | awk '{print $2}' | tr -d '\r')
SH=(); [ -n "$SID" ] && SH=(-H "Mcp-Session-Id: $SID")
curl -s -X POST "$URL" "${H[@]}" "${AUTH[@]}" "${SH[@]}" -d '{"jsonrpc":"2.0","method":"notifications/initialized"}' >/dev/null
curl -s -X POST "$URL" "${H[@]}" "${AUTH[@]}" "${SH[@]}" -d '{"jsonrpc":"2.0","id":2,"method":"tools/list"}'
echo
