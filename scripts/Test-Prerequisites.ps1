<#
.SYNOPSIS
    Tests prerequisite version gates without installing or authenticating tools.
#>

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$verifier = Join-Path $PSScriptRoot 'Verify-Prerequisites.ps1'
$pwsh = Join-Path $PSHOME $(if ($IsWindows) { 'pwsh.exe' } else { 'pwsh' })
$cases = @(
    @{ Version = '1.9.9'; ExitCode = 1; Status = 'FAIL' },
    @{ Version = '2.0.0'; ExitCode = 0; Status = 'PASS' },
    @{ Version = '2.0.1'; ExitCode = 0; Status = 'PASS' },
    @{ Version = '2.0.0'; NodeVersion = 'v22.11.0'; Tool = 'Node.js'; ExitCode = 1; Status = 'FAIL' },
    @{ Version = '2.0.0'; NodeVersion = 'v22.12.0'; Tool = 'Node.js'; ExitCode = 0; Status = 'PASS' }
)

$fixture = @'
param([string]$Verifier, [string]$SquadVersion, [string]$NodeVersion)
function node { $NodeVersion }
function dotnet { '10.0.405' }
function git { 'git version 2.56.1' }
function gh {
    if ($args[0] -eq 'version') {
        'gh version 2.103.3'
    } else {
        'Logged in to github.com account workshop-fixture'
        "Token scopes: 'project'"
    }
}
function copilot {
    if ($args[0] -eq '--version') { 'GitHub Copilot CLI 1.0.129' }
    else { 'Usage: copilot --agent <name>' }
}
function squad { $SquadVersion }
function Get-ExecutionPolicy { 'RemoteSigned' }
$global:LASTEXITCODE = 0
& $Verifier
exit $LASTEXITCODE
'@

foreach ($case in $cases) {
    $escapedVerifier = $verifier.Replace("'", "''")
    $nodeVersion = if ($case.NodeVersion) { $case.NodeVersion } else { 'v22.24.0' }
    $tool = if ($case.Tool) { $case.Tool } else { 'Squad CLI' }
    $found = if ($case.Tool -eq 'Node.js') { $nodeVersion } else { $case.Version }
    $command = "& {`n$fixture`n} -Verifier '$escapedVerifier' -SquadVersion '$($case.Version)' -NodeVersion '$nodeVersion'"
    $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
    $output = (& $pwsh -NoProfile -EncodedCommand $encoded 2>&1) -join "`n"
    $actualExit = $LASTEXITCODE
    $expectedRow = '(?m)^' + $case.Status + '\s+' + [regex]::Escape($tool) + '\s+' + [regex]::Escape($found)

    if ($actualExit -ne $case.ExitCode -or $output -notmatch $expectedRow) {
        throw "${tool} ${found}: expected $($case.Status)/exit $($case.ExitCode), got exit $actualExit.`n$output"
    }

    Write-Host "PASS ${tool} ${found}: verifier reports $($case.Status), exit $actualExit"
}

Write-Host "Prerequisite minimum-version tests OK ($($cases.Count) cases)."
