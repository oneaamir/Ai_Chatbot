@echo off
set "PROJECT_ROOT=%~dp0.."
set "DOTNET_ROOT=%PROJECT_ROOT%\.tools\dotnet"
cmd /K "set DOTNET_ROOT=%DOTNET_ROOT%&& set PATH=%DOTNET_ROOT%;%PATH%&& cd /d %PROJECT_ROOT%&& echo Project root: %PROJECT_ROOT%&& echo Local dotnet is ready. Use: dotnet --version"

