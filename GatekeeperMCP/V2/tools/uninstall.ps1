param(
  [string]$TargetDir = "$PSScriptRoot"
)

$ErrorActionPreference = "Stop"

Write-Host "Uninstalling CAST Dashboards MCP Server package..."

Push-Location $TargetDir
try {
  if (Test-Path ".\service-installer.js") {
    node .\service-installer.js uninstall
    Write-Host "Service uninstalled."
  } else {
    Write-Host "service-installer.js not found. Nothing to uninstall."
  }
}
finally {
  Pop-Location
}
