$ProjectRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$LocalDotnet = Join-Path $ProjectRoot ".tools\dotnet"

if (Test-Path (Join-Path $LocalDotnet "dotnet.exe")) {
    $env:DOTNET_ROOT = $LocalDotnet
    $env:PATH = "$LocalDotnet;$env:PATH"
}

Set-Location $ProjectRoot
& codex --sandbox workspace-write --ask-for-approval on-request

