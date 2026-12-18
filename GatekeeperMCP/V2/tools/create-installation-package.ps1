$ErrorActionPreference = "Stop"

$projectRoot = Resolve-Path "$PSScriptRoot\.."
$distRoot = Join-Path $projectRoot "dist"
$packageRoot = Join-Path $distRoot "GatekeeperMCP-install"
$zipPath = Join-Path $distRoot "GatekeeperMCP-install.zip"

Write-Host "Preparing installation package..."

if (Test-Path $packageRoot) {
  Remove-Item -Recurse -Force $packageRoot
}

if (!(Test-Path $distRoot)) {
  New-Item -ItemType Directory -Path $distRoot | Out-Null
}

Push-Location $projectRoot
try {
  npm run build

  New-Item -ItemType Directory -Path $packageRoot | Out-Null

  Copy-Item -Recurse -Force ".\build" (Join-Path $packageRoot "build")
  Copy-Item -Force ".\service-installer.js" (Join-Path $packageRoot "service-installer.js")
  Copy-Item -Force ".\package.json" (Join-Path $packageRoot "package.json")
  Copy-Item -Force ".\package-lock.json" (Join-Path $packageRoot "package-lock.json")
  Copy-Item -Force ".\configuration.conf" (Join-Path $packageRoot "configuration.conf")
  Copy-Item -Force ".\tools\install.ps1" (Join-Path $packageRoot "install.ps1")
  Copy-Item -Force ".\tools\uninstall.ps1" (Join-Path $packageRoot "uninstall.ps1")
  Copy-Item -Force ".\tools\README-INSTALLER.md" (Join-Path $packageRoot "README-INSTALLER.md")

  if (Test-Path $zipPath) {
    Remove-Item -Force $zipPath
  }

  Compress-Archive -Path (Join-Path $packageRoot "*") -DestinationPath $zipPath -Force

  Write-Host "Package created: $zipPath"
}
finally {
  Pop-Location
}
