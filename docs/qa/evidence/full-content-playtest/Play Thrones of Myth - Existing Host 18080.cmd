@echo off
setlocal
rem Canonical playtest entry for the existing kingdom on :18080.
rem Client package lives under dist\ (gitignored). Historical PermanentClearFog20261129, WindowsHost18080-b76af0b and WindowsHost18080-HudIcons are preserved.
set "PKG=%~dp0..\..\..\..\dist\WindowsHost18080-HudSafeArea\Play Thrones of Myth - Existing Host 18080.cmd"
if not exist "%PKG%" (
  echo Missing client package:
  echo   %~dp0..\..\..\..\dist\WindowsHost18080-HudSafeArea\
  echo Extract dist\Thrones-of-Myth-WindowsHost18080-HudSafeArea.zip there.
  echo Keep the existing host running on http://127.0.0.1:18080.
  exit /b 1
)
call "%PKG%"
