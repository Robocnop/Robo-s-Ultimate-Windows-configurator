# Lance dist\RoboConfigurator.exe dans Windows Sandbox (VM jetable) : test réel, sans toucher au PC.
# Usage : powershell -ExecutionPolicy Bypass -File tests\sandbox.ps1 [-AppArgs "-Lang fr -Skip Office"]
# Prérequis (une fois, en administrateur, puis redémarrer) :
#   Enable-WindowsOptionalFeature -Online -FeatureName Containers-DisposableClientVM -All
# Le journal, les rapports et l'état de la barre des tâches sont recopiés toutes les 10 s dans tests\sandbox-results.
param([string]$AppArgs = "")

$ErrorActionPreference = 'Stop'
if (-not (Test-Path (Join-Path $env:windir 'System32\WindowsSandbox.exe'))) { throw "Windows Sandbox n'est pas activé (voir l'en-tête de ce script)." }

$dist = (Resolve-Path (Join-Path $PSScriptRoot '..\dist')).Path
if (-not (Test-Path (Join-Path $dist 'RoboConfigurator.exe'))) { throw "dist\RoboConfigurator.exe absent : lancer build.ps1 d'abord." }

$results = Join-Path $PSScriptRoot 'sandbox-results'
if (Test-Path $results) { Remove-Item $results -Recurse -Force }
New-Item -ItemType Directory -Force $results | Out-Null

# Exécuté dans la sandbox : lance l'application puis recopie ce qu'il faut relire depuis le PC
$collect = @"
Start-Process 'C:\RoboTest\RoboConfigurator.exe' -ArgumentList '$($AppArgs -replace "'", "''")'
`$out = 'C:\RoboResults'
while (`$true) {
    foreach (`$src in 'C:\RoboConfigurator', 'C:\ProgramData\RoboConfigurator', [Environment]::GetFolderPath('Desktop')) {
        Get-ChildItem `$src -File -Include *.txt, *.log, *.html, *.xml, *.json -Recurse -Depth 1 -ErrorAction SilentlyContinue |
            Where-Object { `$_.Length -lt 20MB } | ForEach-Object { Copy-Item `$_.FullName (Join-Path `$out `$_.Name) -Force -ErrorAction SilentlyContinue }
    }
    `$pins = Join-Path `$env:APPDATA 'Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar'
    `$shell = New-Object -ComObject WScript.Shell
    Get-ChildItem `$pins -Filter *.lnk -ErrorAction SilentlyContinue | ForEach-Object { "`$(`$_.Name) -> `$(`$shell.CreateShortcut(`$_.FullName).TargetPath)" } |
        Set-Content (Join-Path `$out 'epingles.txt') -Encoding UTF8
    Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run', 'HKCU:\Software\Microsoft\Windows\CurrentVersion\RunOnce' -ErrorAction SilentlyContinue |
        Out-String | Set-Content (Join-Path `$out 'demarrage.txt') -Encoding UTF8
    Get-Process RoboConfigurator, BatteryHub, OfficeSetup, OfficeC2RClient, Ninite* -ErrorAction SilentlyContinue | Select-Object Name, Id |
        Out-String | Set-Content (Join-Path `$out 'processus.txt') -Encoding UTF8
    Start-Sleep 10
}
"@
Set-Content -Path (Join-Path $results 'collect.ps1') -Value $collect -Encoding UTF8

$distXml = [System.Security.SecurityElement]::Escape($dist)
$resultsXml = [System.Security.SecurityElement]::Escape($results)
$wsb = @"
<Configuration>
  <Networking>Enable</Networking>
  <MappedFolders>
    <MappedFolder><HostFolder>$distXml</HostFolder><SandboxFolder>C:\RoboTest</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$resultsXml</HostFolder><SandboxFolder>C:\RoboResults</SandboxFolder><ReadOnly>false</ReadOnly></MappedFolder>
  </MappedFolders>
  <LogonCommand>
    <Command>powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Minimized -File C:\RoboResults\collect.ps1</Command>
  </LogonCommand>
</Configuration>
"@
$file = Join-Path $env:TEMP 'RoboConfigurator-test.wsb'
Set-Content -Path $file -Value $wsb -Encoding UTF8
Write-Host "Sandbox lancée. Résultats recopiés dans $results"
Start-Process $file
