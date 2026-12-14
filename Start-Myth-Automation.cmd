@echo off
cd /d "%~dp0"
where node >nul 2>&1
if errorlevel 1 (
  echo Node.js is required.
  exit /b 1
)
echo Myth Automation Hub
echo Dashboard: http://127.0.0.1:18770/
echo Overnight mode stays off until you enable it in the dashboard.
node --experimental-strip-types tools\automation\src\main.ts
