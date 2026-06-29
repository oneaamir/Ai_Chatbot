@echo off
set "PROJECT_ROOT=%~dp0.."
set "DOTNET_ROOT=%PROJECT_ROOT%\.tools\dotnet"
set "PATH=%DOTNET_ROOT%;%PATH%"
"%DOTNET_ROOT%\dotnet.exe" %*

