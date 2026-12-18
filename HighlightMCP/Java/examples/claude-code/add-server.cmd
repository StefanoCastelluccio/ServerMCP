@echo off
rem Registers the Highlight MCP server in Claude Code (user scope = available in every project).
rem HIGHLIGHT_DOMAIN = Highlight domain replacing {domain} in highlight.base-url (e.g. acme).
claude mcp add --transport http --scope user highlight http://127.0.0.1:8765/mcp --header "Authorization: Bearer %HIGHLIGHT_MCP_KEY%" --header "domain: %HIGHLIGHT_DOMAIN%"
claude mcp list