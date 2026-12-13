# Étape Gestionnaire de fichiers dans Windows Sandbox : vrai exe, vraie installation de RustyFiles, sans toucher au PC.
# Trois lancements à la suite, Démarrer cliqué par UI Automation :
#   1. File Converter + RustyFiles + Barre des tâches   2. retour à l'Explorateur (étape seule)   3. de nouveau RustyFiles (étape seule)
# Après chacun : registre, réglages de RustyFiles, épingles, et ce qui s'ouvre vraiment (explorer.exe C:\Windows, raccourci classique).
# Usage : powershell -ExecutionPolicy Bypass -File tests\sandbox-filemanager.ps1   (après build.ps1)
# Résultats : tests\sandbox-filemanager-results\scenario.txt, et le journal de chaque lancement.

$ErrorActionPreference = 'Stop'
if (-not (Test-Path (Join-Path $env:windir 'System32\WindowsSandbox.exe'))) { throw "Windows Sandbox n'est pas activé (voir tests\sandbox.ps1)." }
$dist = (Resolve-Path (Join-Path $PSScriptRoot '..\dist')).Path
$exe = Join-Path $dist 'RoboConfigurator.exe'
if (-not (Test-Path $exe)) { throw "dist\RoboConfigurator.exe absent : lancer build.ps1 d'abord." }

$results = Join-Path $PSScriptRoot 'sandbox-filemanager-results'
if (Test-Path $results) { Remove-Item $results -Recurse -Force }
New-Item -ItemType Directory -Force $results | Out-Null

# Configurations écrites par l'exe lui-même (format exact de configuration.json), dans un processus à part : l'assembly reste verrouillée
$make = @'
param($Exe, $Out)
$asm = [Reflection.Assembly]::LoadFile($Exe)
$type = $asm.GetType('RoboConfigurator.Core.RunConfig')
function Save($name, $steps, $manager) {
    $c = [Activator]::CreateInstance($type)
    $c.Steps = [string[]]$steps; $c.FileManager = $manager
    $c.AutoRestart = $false; $c.CleanUp = $false; $c.OpenResultPage = $false
    $c.Save((Join-Path $Out $name))
}
Save 'config-1.json' @('FileConverter', 'FileManager', 'Taskbar') 'rustyfiles'
Save 'config-2.json' @('FileManager') 'explorer'
Save 'config-3.json' @('FileManager') 'rustyfiles'
'@
$makeFile = Join-Path $results 'make-configs.ps1'
Set-Content $makeFile $make -Encoding UTF8
powershell -NoProfile -ExecutionPolicy Bypass -File $makeFile -Exe $exe -Out $results
if ($LASTEXITCODE -ne 0 -or -not (Test-Path (Join-Path $results 'config-3.json'))) { throw 'Configurations non écrites' }

$scenario = @'
$out = 'C:\RoboResults'; $work = 'C:\RoboConfigurator'
function Note($m) { "$(Get-Date -Format HH:mm:ss) $m" | Add-Content "$out\scenario.txt" -Encoding UTF8 }
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Elevation {
    [DllImport("advapi32.dll")] static extern bool OpenProcessToken(IntPtr h, uint access, out IntPtr token);
    [DllImport("advapi32.dll")] static extern bool GetTokenInformation(IntPtr token, int cls, out int value, int len, out int ret);
    public static string Of(System.Diagnostics.Process p) {
        IntPtr t; int v, r;
        if (!OpenProcessToken(p.Handle, 8, out t)) return "?";
        GetTokenInformation(t, 20, out v, 4, out r);
        return v != 0 ? "elevated" : "not elevated";
    }
}
"@
$A = [Windows.Automation.AutomationElement]

function Find($parent, $prop, $value, $scope = 'Descendants') {
    $parent.FindFirst([Windows.Automation.TreeScope]::$scope, (New-Object Windows.Automation.PropertyCondition($prop, $value)))
}

function Click-Start($proc) {
    for ($i = 0; $i -lt 120; $i++) {
        $win = Find $A::RootElement $A::ProcessIdProperty $proc.Id 'Children'
        if ($win) { $btn = Find $win $A::AutomationIdProperty 'StartButton' }
        if ($btn -and $btn.Current.IsEnabled) { break }
        Start-Sleep 1
    }
    if (-not ($btn -and $btn.Current.IsEnabled)) { Note 'ECHEC : bouton Démarrer introuvable ou inactif'; return $false }
    $btn.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke()
    # Boîte de confirmation : son bouton principal porte le même texte, et le bouton Démarrer de la fenêtre est désactivé pendant la question
    for ($i = 0; $i -lt 30; $i++) {
        Start-Sleep 1
        $windows = $A::RootElement.FindAll([Windows.Automation.TreeScope]::Children, (New-Object Windows.Automation.PropertyCondition($A::ProcessIdProperty, $proc.Id)))
        foreach ($w in $windows) {
            $ok = $w.FindAll([Windows.Automation.TreeScope]::Descendants, (New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, [Windows.Automation.ControlType]::Button))) |
                Where-Object { $_.Current.Name -in 'Démarrer', 'Start' -and $_.Current.IsEnabled -and $_.Current.AutomationId -ne 'StartButton' } | Select-Object -First 1
            if ($ok) { $ok.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke(); Note 'Démarrer cliqué et confirmé'; return $true }
        }
    }
    Note 'ECHEC : boîte de confirmation introuvable'; return $false
}

function Run-App($n) {
    Note "===== Lancement $n ====="
    if (Test-Path $work) { Remove-Item $work -Recurse -Force }
    New-Item -ItemType Directory $work | Out-Null
    Copy-Item "$out\config-$n.json" "$work\configuration.json"
    $desktop = [Environment]::GetFolderPath('Desktop')
    $before = Get-Date
    $proc = Start-Process C:\RoboTest\RoboConfigurator.exe -PassThru
    if (-not (Click-Start $proc)) { return }
    # Fin du déroulement : le rapport du poste est copié sur le Bureau
    for ($i = 0; $i -lt 900; $i++) {
        if (Get-ChildItem $desktop -Filter *.txt -ErrorAction SilentlyContinue | Where-Object { $_.LastWriteTime -gt $before -and $_.Name -match '^(Rapport|Report)-' }) { break }
        Start-Sleep 1
    }
    Start-Sleep 5
    Get-ChildItem $work -Filter *.txt | Where-Object Name -match '^(journal|log)' | ForEach-Object { Copy-Item $_.FullName "$out\run-$n-$($_.Name)" }
    Get-ChildItem $work -Filter *.log -ErrorAction SilentlyContinue | ForEach-Object { Copy-Item $_.FullName "$out\run-$n-$($_.Name)" }
    $log = Get-ChildItem "$out\run-$n-*" -Filter *.txt | Select-Object -First 1
    if ($log) { Select-String $log.FullName -Pattern 'Gestionnaire de fichiers|File manager|RustyFiles|File Converter|fileconverter|Barre des tâches|Taskbar|ERREUR|ERROR|AVERT|WARN' | ForEach-Object { Note "  log: $($_.Line)" } }
    $proc.CloseMainWindow() | Out-Null
    if (-not $proc.WaitForExit(10000)) { $proc.Kill() }
}

function Command($verb) { (Get-ItemProperty "HKCU:\Software\Classes\$verb\command" -ErrorAction SilentlyContinue).'(default)' }

function Check($n) {
    Note "----- État après le lancement $n -----"
    $converter = 'C:\Program Files\File Converter\FileConverter.exe'
    Note "File Converter : $(if (Test-Path $converter) { (Get-Item $converter).VersionInfo.ProductVersion } else { 'absent' }) ; menu clic droit : [$((Get-ChildItem -LiteralPath 'Registry::HKEY_CLASSES_ROOT\*\shellex\ContextMenuHandlers' -ErrorAction SilentlyContinue | Where-Object PSChildName -match 'onvert' | ForEach-Object PSChildName) -join ', ')]"
    Note "Folder\shell\open = $(Command 'Folder\shell\open')"
    Note "Folder\shell\explore = $(Command 'Folder\shell\explore')"
    Note "Win+E = $(Command 'CLSID\{52205fd8-5dfb-447d-801a-d0b52f2e83e1}\shell\opennewwindow')"
    Note "Run rustyfiles = $((Get-ItemProperty HKCU:\Software\Microsoft\Windows\CurrentVersion\Run -ErrorAction SilentlyContinue).rustyfiles)"
    $settings = "$env:APPDATA\rustyfiles\settings.toml"
    if (Test-Path $settings) { Select-String $settings -Pattern '^(catch_explorer_windows|run_in_background|first_start_ms) ' | ForEach-Object { Note "settings: $($_.Line)" } } else { Note 'settings.toml absent' }
    foreach ($p in Get-Process rustyfiles, explorer -ErrorAction SilentlyContinue) { Note "processus $($p.Name) $($p.Id) $([Elevation]::Of($p)) [$($p.MainWindowTitle)]" }
    $shell = New-Object -ComObject WScript.Shell
    foreach ($lnk in Get-ChildItem "$env:APPDATA\Microsoft\Windows\Start Menu\Programs" -Filter '*(cl*).lnk' -ErrorAction SilentlyContinue) {
        $s = $shell.CreateShortcut($lnk.FullName); Note "raccourci $($lnk.Name) -> $($s.TargetPath) $($s.Arguments)"
    }
    $layout = 'C:\ProgramData\RoboConfigurator\BarreDesTaches.xml'
    if (Test-Path $layout) { Select-String $layout -Pattern 'DesktopApp ' | Select-Object -First 1 | ForEach-Object { Note "1re épingle : $($_.Line.Trim())" } }
    $pins = "$env:APPDATA\Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar"
    Note "épingles : $((Get-ChildItem $pins -Filter *.lnk -ErrorAction SilentlyContinue | ForEach-Object { $_.BaseName + ' -> ' + $shell.CreateShortcut($_.FullName).TargetPath }) -join ' | ')"

    # Ce qui s'ouvre vraiment
    $apps = New-Object -ComObject Shell.Application
    $apps.Windows() | ForEach-Object { $_.Quit() }
    Start-Process explorer.exe -ArgumentList 'C:\Windows'
    # Jusqu'à 20 s : la fenêtre apparaît soit dans l'Explorateur, soit dans RustyFiles
    for ($i = 0; $i -lt 20; $i++) {
        Start-Sleep 1
        if ($apps.Windows().Count -gt 0 -or (Get-Process rustyfiles -ErrorAction SilentlyContinue | Where-Object MainWindowTitle -match 'Windows')) { break }
    }
    Start-Sleep 2
    Note "explorer.exe C:\Windows -> fenêtres Explorateur : [$(($apps.Windows() | ForEach-Object LocationName) -join ', ')] ; RustyFiles : [$((Get-Process rustyfiles -ErrorAction SilentlyContinue | ForEach-Object MainWindowTitle | Where-Object { $_ }) -join ', ')]"
    $apps.Windows() | ForEach-Object { $_.Quit() }
    $classic = Get-ChildItem "$env:APPDATA\Microsoft\Windows\Start Menu\Programs" -Filter '*(cl*).lnk' -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($classic) {
        Start-Process $classic.FullName
        Start-Sleep 8
        Note "raccourci classique -> fenêtres Explorateur : [$(($apps.Windows() | ForEach-Object LocationName) -join ', ')]"
        $apps.Windows() | ForEach-Object { $_.Quit() }
    }
}

Note "Sandbox : Windows $([Environment]::OSVersion.Version), utilisateur $env:USERNAME"
foreach ($n in 1, 2, 3) { Run-App $n; Check $n }
Note 'FIN'
'@
Set-Content (Join-Path $results 'scenario.ps1') $scenario -Encoding UTF8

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
    <Command>powershell -NoProfile -ExecutionPolicy Bypass -WindowStyle Minimized -File C:\RoboResults\scenario.ps1</Command>
  </LogonCommand>
</Configuration>
"@
$file = Join-Path $env:TEMP 'RoboConfigurator-filemanager.wsb'
Set-Content -Path $file -Value $wsb -Encoding UTF8
Write-Host "Sandbox lancée. Suivi : $results\scenario.txt (FIN à la dernière ligne, une dizaine de minutes)"
Start-Process $file
