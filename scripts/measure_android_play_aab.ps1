# Measure / validate a Play-oriented AAB with Unity's OpenJDK + bundled bundletool.
param(
  [Parameter(Mandatory = $true)][string]$AabPath,
  [string]$OutDir = "",
  [string]$DeviceSpec = ""
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
if (-not $OutDir) { $OutDir = Join-Path $root "dist\Android" }
if (-not $DeviceSpec) { $DeviceSpec = Join-Path $root "docs\qa\evidence\android-size\device-spec-arm64.json" }
$java = "C:\Program Files\Unity\Hub\Editor\6000.3.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\java.exe"
$jar = Join-Path $root "docs\qa\evidence\android-size\bundletool-all.jar"
$buildTools = "C:\Program Files\Unity\Hub\Editor\6000.3.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\build-tools\36.0.0"
$adb = "C:\Program Files\Unity\Hub\Editor\6000.3.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
if (-not (Test-Path $AabPath)) { throw "Missing AAB: $AabPath" }
if (-not (Test-Path $java)) { throw "Missing Unity OpenJDK java.exe" }
if (-not (Test-Path $jar)) { throw "Missing bundletool-all.jar" }
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
$evidence = Join-Path $root "docs\qa\evidence\android-play-internal"
New-Item -ItemType Directory -Force -Path $evidence | Out-Null

Write-Output "=== bundletool validate ==="
& $java -jar $jar validate --bundle=$AabPath 2>&1 | Tee-Object -FilePath (Join-Path $evidence "bundletool-validate-$stamp.txt")

Write-Output "=== jarsigner -verify ==="
$jarsigner = Join-Path (Split-Path $java) "jarsigner.exe"
if (Test-Path $jarsigner) {
  & $jarsigner -verify -verbose -certs $AabPath 2>&1 | Select-Object -First 80 | Tee-Object -FilePath (Join-Path $evidence "jarsigner-verify-$stamp.txt")
} else {
  "jarsigner not found next to OpenJDK" | Tee-Object -FilePath (Join-Path $evidence "jarsigner-verify-$stamp.txt")
}

$apks = Join-Path $OutDir ("ThronesOfMyth-PlayInternal-" + $stamp + "-arm64.apks")
$universalApks = Join-Path $OutDir ("ThronesOfMyth-PlayInternal-" + $stamp + "-universal.apks")
if (Test-Path $apks) { Remove-Item $apks -Force }
if (Test-Path $universalApks) { Remove-Item $universalApks -Force }

Write-Output "=== build-apks device-spec ==="
& $java -jar $jar build-apks --bundle=$AabPath --output=$apks --device-spec=$DeviceSpec 2>&1 | Tee-Object -FilePath (Join-Path $evidence "build-apks-device-$stamp.txt")
Write-Output "=== get-size total (ARM64 phone profile) ==="
& $java -jar $jar get-size total --apks=$apks --device-spec=$DeviceSpec 2>&1 | Tee-Object -FilePath (Join-Path $evidence "get-size-arm64-$stamp.txt")

Write-Output "=== build-apks universal ==="
& $java -jar $jar build-apks --bundle=$AabPath --output=$universalApks --mode=universal 2>&1 | Tee-Object -FilePath (Join-Path $evidence "build-apks-universal-$stamp.txt")
$extract = Join-Path $OutDir ("extract-universal-" + $stamp)
if (Test-Path $extract) { Remove-Item -Recurse -Force $extract }
New-Item -ItemType Directory -Force -Path $extract | Out-Null
# Expand-Archive only accepts .zip; .apks is a zip container.
$universalZip = Join-Path $OutDir ("ThronesOfMyth-PlayInternal-" + $stamp + "-universal.zip")
Copy-Item -Force $universalApks $universalZip
Expand-Archive -LiteralPath $universalZip -DestinationPath $extract -Force
$srcApk = Get-ChildItem $extract -Filter "*.apk" | Select-Object -First 1
if (-not $srcApk) { throw "Universal APKS had no APK" }
$apkOut = Join-Path $OutDir ("ThronesOfMyth-PlayInternal-" + $stamp + "-arm64.apk")
Copy-Item -Force $srcApk.FullName $apkOut
Remove-Item -Force $universalZip -ErrorAction SilentlyContinue

# Stable names requested by the user
$stableAab = Join-Path $OutDir "ThronesOfMyth-PlayInternal.aab"
$stableApk = Join-Path $OutDir "ThronesOfMyth-PlayInternal-direct-install.apk"
Copy-Item -Force $AabPath $stableAab
Copy-Item -Force $apkOut $stableApk

$aabSha = (Get-FileHash -Algorithm SHA256 $stableAab).Hash.ToLowerInvariant()
$apkSha = (Get-FileHash -Algorithm SHA256 $stableApk).Hash.ToLowerInvariant()
$sizeText = Get-Content (Join-Path $evidence "get-size-arm64-$stamp.txt") -Raw
$summary = [ordered]@{
  aab = $stableAab
  apk = $stableApk
  aabSha256 = $aabSha
  apkSha256 = $apkSha
  aabBytes = (Get-Item $stableAab).Length
  apkBytes = (Get-Item $stableApk).Length
  getSizeArm64 = $sizeText.Trim()
  deviceSpec = $DeviceSpec
  packageId = "com.thronesofmyth.kingdom"
  versionCode = 2
  versionName = "0.45.0"
}
$summary | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $evidence "deliverable-summary-$stamp.json")
$summary | ConvertTo-Json | Set-Content -Encoding utf8 (Join-Path $OutDir "README-deliverables.json")
Write-Output ($summary | ConvertTo-Json)

# Optional install if a device is connected
$devices = & $adb devices 2>&1 | Select-String -Pattern "`tdevice$"
if ($devices) {
  Write-Output "=== adb install ==="
  & $adb install -r $stableApk 2>&1 | Tee-Object -FilePath (Join-Path $evidence "adb-install-$stamp.txt")
} else {
  "No adb device attached; install step skipped." | Tee-Object -FilePath (Join-Path $evidence "adb-install-$stamp.txt")
}
