# Rebuild the stable Windows desktop package and refresh the Desktop shortcut.
# Invoked after publish_task.py --push, or manually:
#   powershell -NoProfile -ExecutionPolicy Bypass -File scripts/refresh_desktop_pc.ps1
param(
  [string]$UnityExe = "C:\Program Files\Unity\Hub\Editor\6000.3.0f1\Editor\Unity.exe",
  [string]$PackageName = "Desktop",
  [switch]$SkipBuild
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$package = Join-Path $root "dist\$PackageName"
$log = Join-Path $root "work\unity-logs\desktop-pc-refresh.log"
$icon = Join-Path $root "packaging\windows\ThronesOfMyth.ico"
$shortcutPath = Join-Path ([Environment]::GetFolderPath("Desktop")) "Thrones of Myth.lnk"

New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null

if (-not $SkipBuild) {
  if (-not (Test-Path $UnityExe)) { throw "Unity Editor not found: $UnityExe" }
  Write-Output "Building Windows package dist\$PackageName from current worktree…"
  # Unity may detach from the console; wait on the process handle explicitly.
  $proc = Start-Process -FilePath $UnityExe -ArgumentList @(
    "-batchmode", "-nographics", "-quit",
    "-projectPath", (Join-Path $root "client"),
    "-executeMethod", "ThronesOfMyth.Editor.WindowsPlaytestBuilder.BuildFromCommandLine",
    "-thronesFullPackage", $PackageName,
    "-logFile", $log
  ) -PassThru -WindowStyle Hidden
  Wait-Process -Id $proc.Id
  $code = $proc.ExitCode
  if ($null -eq $code) { $code = 0 }
  if ($code -ne 0) {
    throw "Unity desktop build failed (exit $code). See $log"
  }
  if (-not (Test-Path (Join-Path $package "Game\ThronesOfMyth.exe"))) {
    throw "Desktop package missing Game\ThronesOfMyth.exe after build. See $log"
  }
  Write-Output "Desktop package ready: $package"
}

$startCmd = Join-Path $package "Start Thrones of Myth.cmd"
if (-not (Test-Path $startCmd)) { throw "Missing launcher: $startCmd" }

$wsh = New-Object -ComObject WScript.Shell
$shortcut = $wsh.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $startCmd
$shortcut.WorkingDirectory = $package
$shortcut.WindowStyle = 1
$shortcut.Description = "Thrones of Myth (local PC playtest)"
if (Test-Path $icon) { $shortcut.IconLocation = "$icon,0" }
$shortcut.Save()
Write-Output "Desktop shortcut: $shortcutPath"
Write-Output "Launch: $startCmd"
