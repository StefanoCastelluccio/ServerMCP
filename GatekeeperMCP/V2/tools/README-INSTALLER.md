# Installation Package Guide

## Contents

- build/
- service-installer.js
- package.json
- package-lock.json
- configuration.conf
- install.ps1
- uninstall.ps1

## Create Package

From project root:

```powershell
npm run package-install
```

Generated outputs:

- `dist/GatekeeperMCP-install.zip`
- `dist/GatekeeperMCP-install/`

## Install

Run PowerShell as Administrator from package folder:

```powershell
.\install.ps1
```

## Uninstall

Run PowerShell as Administrator from package folder:

```powershell
.\uninstall.ps1
```

## Configure

Edit `configuration.conf` before installation.

Runtime config priority:

1. `configuration.conf`
2. `config.json` (fallback if conf is missing)

Main keys:

- `baseUrl`
- `apiKey` or `username/password`
- `server.version`
- `http.host`
- `http.port`
- `http.path`

## Logs

At runtime logs are written under `log/` in the installation folder.

Startup log line includes configured version.
