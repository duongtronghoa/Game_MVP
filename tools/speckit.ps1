# Run the project-pinned Spec Kit without changing the global CLI installation.
param(
    [Parameter(Position = 0, ValueFromRemainingArguments = $true)]
    [string[]]$SpecifyArguments
)

$ErrorActionPreference = 'Stop'
if (-not (Get-Command uvx -ErrorAction SilentlyContinue)) {
    throw 'uvx is required. Install uv, then run this command again.'
}

$projectRoot = Split-Path -Parent $PSScriptRoot
# GitHub Spec Kit v1.2.3, pinned to an immutable commit.
$specKitSource = 'git+https://github.com/github/spec-kit.git@5ea8b1cf0a38699340a38e00d02770308997d8c0'
$commandExitCode = 1
Push-Location -LiteralPath $projectRoot
try {
    & uvx --python 3.11 --from $specKitSource specify @SpecifyArguments
    $commandExitCode = $LASTEXITCODE
} finally {
    Pop-Location
}
exit $commandExitCode
