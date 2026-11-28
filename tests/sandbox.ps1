# Lance dist\RoboConfigurator.exe dans Windows Sandbox (VM jetable) : test réel, sans toucher au PC.
# Usage : powershell -ExecutionPolicy Bypass -File tests\sandbox.ps1 [-AppArgs "-Lang fr -Skip Office"]
# Prérequis (une fois, en administrateur, puis redémarrer) :
#   Enable-WindowsOptionalFeature -Online -FeatureName Containers-DisposableClientVM -All
param([string]$AppArgs = "")

$ErrorActionPreference = 'Stop'
if (-not (Test-Path (Join-Path $env:windir 'System32\WindowsSandbox.exe'))) { throw "Windows Sandbox n'est pas activé (voir l'en-tête de ce script)." }

$dist = (Resolve-Path (Join-Path $PSScriptRoot '..\dist')).Path
if (-not (Test-Path (Join-Path $dist 'RoboConfigurator.exe'))) { throw "dist\RoboConfigurator.exe absent : lancer build.ps1 d'abord." }

# Dossier partagé en écriture : y copier depuis la sandbox le journal et les rapports à garder
$results = Join-Path $PSScriptRoot 'sandbox-results'
New-Item -ItemType Directory -Force $results | Out-Null

$wsb = @"
<Configuration>
  <Networking>Enable</Networking>
  <MappedFolders>
    <MappedFolder><HostFolder>$dist</HostFolder><SandboxFolder>C:\RoboTest</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$results</HostFolder><SandboxFolder>C:\RoboResults</SandboxFolder><ReadOnly>false</ReadOnly></MappedFolder>
  </MappedFolders>
  <LogonCommand>
    <Command>cmd /c start "" C:\RoboTest\RoboConfigurator.exe $AppArgs</Command>
  </LogonCommand>
</Configuration>
"@
$file = Join-Path $env:TEMP 'RoboConfigurator-test.wsb'
Set-Content -Path $file -Value $wsb -Encoding UTF8
Write-Host "Sandbox lancée. Résultats à copier dans C:\RoboResults (visible ici : $results)."
Start-Process $file
