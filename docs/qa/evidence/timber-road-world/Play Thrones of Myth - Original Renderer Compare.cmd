@echo off
setlocal
rem Comparison launcher: current / original renderer (no Timber Road flag).
set "PKG=%~dp0..\..\..\..\dist\TimberRoadWorld-Review"
if not exist "%PKG%\Game\ThronesOfMyth.exe" (
  echo Missing review client:
  echo   %PKG%
  exit /b 1
)
cd /d "%PKG%\Game"
set "SERVER=%THRONES_SERVER%"
if "%SERVER%"=="" set "SERVER=http://127.0.0.1:8080"
start "Thrones Original Renderer Compare" ThronesOfMyth.exe --thrones-client-only --thrones-server %SERVER% -screen-fullscreen 0 -screen-width 1600 -screen-height 900
