@echo off
setlocal
rem Timber Road painted-world review. Default renderer stays available without --thrones-timber-road-world.
set "PKG=%~dp0..\..\..\..\dist\TimberRoadWorld-Review"
if not exist "%PKG%\Game\ThronesOfMyth.exe" (
  echo Missing review client:
  echo   %PKG%
  echo Build with Unity: -executeMethod ThronesOfMyth.Editor.TimberRoadReviewBuild.BuildFromCommandLine
  exit /b 1
)
cd /d "%PKG%\Game"
set "SERVER=%THRONES_SERVER%"
if "%SERVER%"=="" set "SERVER=http://127.0.0.1:8080"
start "Thrones Timber Road Painted World" ThronesOfMyth.exe --thrones-timber-road-world --thrones-client-only --thrones-server %SERVER% --thrones-record -screen-fullscreen 0 -screen-width 1600 -screen-height 900
