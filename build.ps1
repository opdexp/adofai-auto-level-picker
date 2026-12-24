param(
    [string]$GameDir = "F:\SteamLibrary\steamapps\common\A Dance of Fire and Ice"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

dotnet build -c Release -p:GameDir="$GameDir"

$dist = Join-Path $root "dist\AutoLevelPicker"
New-Item -ItemType Directory -Force -Path $dist | Out-Null

Copy-Item (Join-Path $root "bin\Release\AutoLevelPicker.dll") $dist -Force
Copy-Item (Join-Path $root "Info.json") $dist -Force
Copy-Item (Join-Path $root "README.md") $dist -Force

$zip = Join-Path $root "dist\AutoLevelPicker-1.2.0.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path $dist -DestinationPath $zip

Write-Host ""
Write-Host "Built: $dist"
Write-Host "Zip:   $zip"
