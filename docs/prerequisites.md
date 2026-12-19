# Prerequisites

> **Runs on PowerShell 7 (cross-platform).** Run `pwsh ./scripts/Verify-Prerequisites.ps1` from the repo root to check all tools in one pass.

This page is the authoritative prerequisites reference for the Squad Workshop. All modules link here.

---

## Summary

| Tool | Minimum version | Check command | Download / install link | Install |
|---|---|---|---|---|
| Node.js | 22.12.0 | `node --version` | [nodejs.org/en/download](https://nodejs.org/en/download) | Windows: `winget install OpenJS.NodeJS.22`; macOS: `brew install node@22` |
| .NET SDK | 10.0.0 | `dotnet --version` | [learn.microsoft.com/dotnet/core/install](https://learn.microsoft.com/dotnet/core/install/) | Windows: `winget install Microsoft.DotNet.SDK.10`; macOS: `brew install --cask dotnet-sdk` |
| Git | any recent | `git --version` | [git-scm.com/downloads](https://git-scm.com/downloads) | Windows: `winget install Git.Git`; macOS: `brew install git` |
| GitHub CLI | 2.89.0 | `gh version` | [cli.github.com](https://cli.github.com/) | Windows: `winget install GitHub.cli`; macOS: `brew install gh` |
| GitHub CLI auth | logged in with `project` scope | `gh auth status` | [GitHub CLI auth docs](https://cli.github.com/manual/gh_auth_login) | `gh auth login -s project` |
| GitHub Copilot CLI | current | `copilot --version` | [npm registry package metadata](https://registry.npmjs.org/@github/copilot/latest) | `npm install -g @github/copilot` |
| Squad CLI | 2.0.0 | `squad --version` | [npm registry package metadata](https://registry.npmjs.org/@bradygaster/squad-cli/2.0.0) | `npm install -g @bradygaster/squad-cli@2.0.0` |
| PowerShell 7 | 7.x | `pwsh --version` | [PowerShell latest release](https://github.com/PowerShell/PowerShell/releases/latest) | Windows: `winget install Microsoft.PowerShell`; macOS: `brew install powershell` |

The GitHub Copilot CLI provides the Copilot integration used by this workshop. Install it from the public npm registry (`npm install -g @github/copilot`).

> **Install Node.js first** — use **22.12.0+** for this workshop, including the recovery checkpoint's Vite frontend. Squad's own `node:sqlite` health check has a lower 22.5.0 minimum; passing that check alone does not satisfy the frontend requirement.

---

## Detailed install instructions

### 1. Node.js 22.12.0 or later

```powershell
node --version       # Expected: v22.12.0 or later
```

Download: https://nodejs.org/en/download

- **Windows:** `winget install OpenJS.NodeJS.22 --accept-source-agreements --accept-package-agreements`
- **macOS:** `brew install node@22` or use `nvm install 22`
- **Linux (Debian/Ubuntu):** `curl -fsSL https://deb.nodesource.com/setup_22.x | sudo -E bash - && sudo apt-get install -y nodejs`

Restart your terminal after installing so the new `node` is on PATH.

### 2. .NET 10 LTS or later

```powershell
dotnet --version     # Expected: 10.x.x
```

Install guide: https://learn.microsoft.com/dotnet/core/install/

- **Windows:** `winget install Microsoft.DotNet.SDK.10 --accept-source-agreements --accept-package-agreements`
- **macOS:** `brew install --cask dotnet-sdk` or use Microsoft's `dotnet-install.sh --channel 10.0`
- **Linux (Debian/Ubuntu):** use the Microsoft or distro feed for `dotnet-sdk-10.0`, or `dotnet-install.sh --channel 10.0`

### 3. Git

```powershell
git --version
```

Download: https://git-scm.com/downloads

- **Windows:** `winget install Git.Git --accept-source-agreements --accept-package-agreements`
- **macOS:** `brew install git`
- **Linux:** `sudo apt-get update && sudo apt-get install -y git`

### 4. GitHub CLI (`gh`) — 2.89.0 or later

```powershell
gh version
```

Download: https://cli.github.com/

- **Windows:** `winget install GitHub.cli`
- **macOS:** `brew install gh`
- **Linux:** use the official GitHub CLI package instructions at `cli.github.com`.

### 5. GitHub CLI authentication

```powershell
gh auth status
```

If not authenticated:

```powershell
gh auth login -s project
gh auth status
```

Select `GitHub.com` → `HTTPS` → authenticate via browser. Verify the displayed account is the intended account and has access to the lab repo or organization.

### 6. GitHub Copilot CLI

```powershell
copilot --version
copilot --help
```

Package metadata: https://registry.npmjs.org/@github/copilot/latest

All OSes, after Node.js is installed:

```powershell
npm install -g @github/copilot
```

After installing, restart the terminal and rerun `copilot --version`.

### 7. Squad CLI — tested baseline 2.0.0

```powershell
squad --version
```

Package metadata: https://registry.npmjs.org/@bradygaster/squad-cli/latest

All OSes, after Node.js is installed:

```powershell
npm install -g @bradygaster/squad-cli@2.0.0
squad --version   # Expected: 2.0.0
```

Validated on **2026-12-19**. Newer **2.0.x** releases should also work, but use the pinned version for the workshop. The verifier enforces a minimum of 2.0.0; passing it is not evidence that every future major release was tested.

If the reported version is older after installation, see [older Squad on PATH](troubleshooting.md#an-older-squad-shadows-the-npm-install-on-path). Check `Get-Command squad -All` and `where.exe squad` before reinstalling.

**Windows/npm 2.0.0 — one-time pre-class setup:** persist the JavaScript entry for the project MCP launcher at user level and also set it in the current process:

```powershell
if ($IsWindows) {
    $cli = Join-Path (npm root -g).Trim() '@bradygaster\squad-cli\dist\cli-entry.js'
    if (-not (Test-Path -LiteralPath $cli -PathType Leaf)) {
        throw "Install Squad CLI 2.0.0 first."
    }
    [Environment]::SetEnvironmentVariable('SQUAD_CLI', $cli, 'User')
    $env:SQUAD_CLI = $cli
}
```

Fully restart terminal/IDE/Copilot hosts before class; a new tab in an old host may inherit stale environment. After lab initialization, require `squad doctor` to report `0 failed` before launching Copilot. Repeat setup if npm's installation path changes; remove/update the variable when abandoning this installation. Never commit the absolute path. macOS/Linux do not need this Windows-shim workaround.

The explicit entry changed the smoke-test doctor result from `12 passed, 1 failed` to `13 passed, 0 failed`. Details: [Windows npm bridge](troubleshooting.md#windows-npm-bridge-cannot-resolve-the-cli).

### 8. PowerShell 7 + Windows execution policy

```powershell
pwsh --version
```

Download: https://github.com/PowerShell/PowerShell/releases/latest

- **Windows:** `winget install Microsoft.PowerShell`
- **macOS:** `brew install powershell`
- **Linux:** install the `powershell` package from Microsoft's feed.

Windows-only execution policy fix:

```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned -Force
```

---

## Verify all tools in one pass

From the repo root:

```powershell
pwsh ./scripts/Verify-Prerequisites.ps1
```

All lines should show `PASS` and the summary should show `0 failed`. Fix any that don't before opening any module.

---

## Troubleshooting install problems

See [troubleshooting.md](troubleshooting.md) for known failure patterns, exact error text, and fixes.
