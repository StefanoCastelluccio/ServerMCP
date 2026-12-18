Create an MCP server for the application "Highlight" which REST API (swagger) is defined here:

https://rpa.casthighlight.com/api-doc/index.html

# General references
"Highlight" is a software asset management platform, which enables IT organization to have views over their software portfolio, with regards to:
- technical debt
- software health
- maintenance
- third-party software risks
- cloud readiness
- Green coding
- Agentic readiness

# Constraints
The MCP server must run as a Windows service. You must provide
- install, start, stop, uninstall batches for the service
- comprehensive documentation, including a "quick start"
- The project must be developed in C# for .NET Core 
- You can leverage the Microsoft.Extensions.AI and Microsoft.Extensions.AI.Abstractions to ease the development for .NET Core
- The MCP server should work in agentic systems through a direct HTTP connection
- Generate configuration documentation to be used with generic agentic systems, VSCode and Claude in details. Give json config files examples for VSCode (mcp.json) and Claude