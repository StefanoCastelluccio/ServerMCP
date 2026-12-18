param(
  [string]$TargetDir = "$PSScriptRoot"
)

$ErrorActionPreference = "Stop"

Write-Host "Installing CAST Dashboards MCP Server package..."

if (!(Test-Path $TargetDir)) {
  New-Item -ItemType Directory -Path $TargetDir | Out-Null
}

Push-Location $TargetDir
try {
  if (!(Test-Path ".\configuration.conf")) {
    throw "configuration.conf not found in package directory."
  }

  if (!(Test-Path ".\build\index.js")) {
    throw "build output not found. Ensure package contains build folder."
  }

  if (!(Test-Path ".\package.json")) {
    throw "package.json not found in package directory."
  }

  Write-Host "Installing production dependencies..."
  npm install --omit=dev

  Write-Host "Installing Windows service..."
  node .\service-installer.js install

  Write-Host "Installation completed."
  Write-Host "Health endpoint: http://127.0.0.1:3100/health"
}
finally {
  Pop-Location
}
