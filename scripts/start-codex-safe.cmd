@echo off
set "PROJECT_ROOT=%~dp0.."
set "DOTNET_ROOT=%PROJECT_ROOT%\.tools\dotnet"
set "PATH=%DOTNET_ROOT%;%PATH%"
cd /d "%PROJECT_ROOT%"
codex --sandbox workspace-write --ask-for-approval on-request

