@echo off
setlocal
rem Disposable Form March → Send → Recall landscape client. Prefer a local-playtest guest; do not wipe Host 18080.
set "PKG=%~dp0..\..\..\..\dist\WindowsHost18080-FormMarch"
if not exist "%PKG%\Game\ThronesOfMyth.exe" (
  echo Missing client package:
  echo   %PKG%
  echo Extract dist\Thrones-of-Myth-WindowsHost18080-FormMarch.zip there.
  exit /b 1
)
cd /d "%PKG%\Game"
rem Simulator: Windows landscape 16:9 1280x720 with left camera cutout 88px.
rem Default server is disposable local-playtest :18191. Override with THRONES_SERVER if needed.
set "SERVER=%THRONES_SERVER%"
if "%SERVER%"=="" set "SERVER=http://127.0.0.1:18191"
start "Thrones Form March Recall 16x9" ThronesOfMyth.exe --thrones-client-only --thrones-server %SERVER% --thrones-record --thrones-cutout=left:88 -screen-fullscreen 0 -screen-width 1280 -screen-height 720
