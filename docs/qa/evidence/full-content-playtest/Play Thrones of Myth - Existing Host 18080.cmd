@echo off
setlocal
rem Canonical playtest entry for the existing kingdom on :18080.
rem Client package lives under dist\ (gitignored). Historical PermanentClearFog20261129 is preserved and is NOT this entry.
set "PKG=%~dp0..\..\..\..\dist\WindowsHost18080-b76af0b\Play Thrones of Myth - Existing Host 18080.cmd"
if not exist "%PKG%" (
  echo Missing client package:
  echo   %~dp0..\..\..\..\dist\WindowsHost18080-b76af0b\
  echo Extract dist\Thrones-of-Myth-Existing-Host-18080-b76af0b.zip there, or copy from the ui worktree dist folder.
  echo Keep scripts\host_full_content_playtest.mjs running on http://127.0.0.1:18080.
  exit /b 1
)
call "%PKG%"
