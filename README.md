<div align="center">

<img src="docs/icon.png" width="96" alt="">

# Robo's Ultimate Windows Configurator

**One double-click after installing Windows 10 or 11, and the PC sets itself up.**

[![Version](https://img.shields.io/github/v/release/Robocnop/Robo-s-Ultimate-Windows-configurator?label=version&color=0078D4)](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Robocnop/Robo-s-Ultimate-Windows-configurator/total?label=downloads&color=2ea043)](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases)
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows11&logoColor=white)
![.NET Framework 4.7.2](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Portable](https://img.shields.io/badge/portable-single%20exe-2ea043)
![English | Français](https://img.shields.io/badge/lang-English%20%7C%20Fran%C3%A7ais-lightgrey)
[![License: GPL v3](https://img.shields.io/badge/license-GPLv3-blue)](LICENSE)

[Download](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/latest) ·
[Usage](#usage) ·
[What it does](#what-it-does) ·
[Options](#command-line-options) ·
[After the run](#recommended-after-the-run) ·
[Contributing](CONTRIBUTING.md)

<img src="https://flagcdn.com/20x15/fr.png" width="20" height="15" alt="FR"> [Lire en français](README.fr.md)

</div>

<table>
<tr>
<td width="40%">
<video src="https://github.com/user-attachments/assets/0899bf5c-f156-46f8-a83d-7d801201e16a" controls muted></video>
</td>
<td>

### At a glance

- **Software** through Ninite: 7-Zip, Chrome, Firefox, Foxit Reader and Notepad++ by default, plus or minus
  the apps you pick from about 80.
- **Clean-up**: CrapFixer's recommended tweaks, dark theme, bloatware removed.
- **Edge** cleanly uninstalled, WebView2 kept.
- **Taskbar** sorted the way you choose: by default File Explorer, Firefox, Command Prompt, PowerShell,
  Settings, Control Panel.
- **BatteryHub**: battery level of wireless mice, headsets and controllers on the taskbar.
- **File Converter**: convert and compress images, audio, video and documents from their right-click menu.
- **File manager** of your choice: Windows' File Explorer, or [RustyFiles](https://github.com/gelenmedya/rustyfiles)
  in its place (folders, Win+E, taskbar) with File Explorer still at hand. Can be switched at any time.
- **Office** installed from Microsoft's official servers, in the PC's language, and **Windows activated** (key
  provided or the BIOS OEM key).
- **PC report** on the desktop and a **result page** opened in the browser, PC renaming, clean-up and restart.

A single portable app with nothing to install and a Windows 11 look: light or dark theme and accent
colour taken from Windows, Mica effect. It speaks English, or French on a French Windows.

Interrupted? On the next launch it picks up right where it left off. Outdated? It tells you when a newer
exe is available.

</td>
</tr>
</table>

## Usage

1. [Download `RoboConfigurator.exe`](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/latest)
   and copy it to the PC (USB stick, etc.).
2. Double-click it and accept the administrator prompt.
3. Adjust the settings, then click **Start**.

On launch, the app shows the PC (name, model, Windows version, activation) and lets you set everything up
from the menu on the left:

- **PC**: new PC name and steps to run.
- **Applications**: apps installed by Ninite, each shown with its logo. The default selection is already
  checked; add or remove apps (browsers, messaging, media, utilities, developer tools...).
- **Taskbar**: what is pinned and in which order (File Explorer, Firefox, Chrome, Notepad++, Command Prompt,
  PowerShell, Terminal, Settings, Control Panel). Command Prompt sits right next to PowerShell by default.
  Below the pins: alignment, search, Task view button and widgets (each can be left unchanged). **Add a shortcut...**
  pins any other app from its Start menu shortcut.
- **Options**: CrapFixer tweaks (recommended or all), file manager (File Explorer or RustyFiles), Windows key and
  edition, Office version and language, result page, restart and clean-up at the end.

**Export** / **Import** (bottom left) save these settings to a file and load them on the next PC; the PC name and
Windows key are never exported.

If a Windows key is stored in the BIOS, it is pointed out. If a newer version of the app has been released,
a banner suggests downloading the latest `RoboConfigurator.exe`.

<table>
<tr>
<td width="33%"><img src="docs/en/capture-configuration.png" alt="Settings screen"></td>
<td width="33%"><img src="docs/en/capture-applications.png" alt="Choosing the Ninite apps"></td>
<td width="33%"><img src="docs/en/capture-execution.png" alt="Setup in progress"></td>
</tr>
<tr>
<td align="center"><sub>Configure this PC</sub></td>
<td align="center"><sub>Applications</sub></td>
<td align="center"><sub>Setting up</sub></td>
</tr>
</table>

Once started, the setup runs on its own until the end: only Ninite asks you to click **Close**. Each step
shows its progress, and a detailed log is available in the app.

> [!TIP]
> If the app is interrupted, it reloads the settings on the next launch and skips the steps already done
> (marked “Already done”). The **Start over** button forgets what was done.

## What it does

| Step | What it does | Automatic? |
|---|---|---|
| **Ninite** | Installs the apps chosen in **Applications** (by default 7-Zip, Chrome, Firefox, Foxit Reader and Notepad++) | Yes, click **Close** at the end |
| **BatteryHub** | Installs [BatteryHub](https://github.com/imacnop/Wireless-Device-Battery-Monitor) for the signed-in account (silent install, SHA-256 checked) and starts it with Windows: battery level of wireless mice, headsets, keyboards and controllers on the taskbar. Skipped if already installed (it updates itself) | Fully |
| **File Converter** | Installs [File Converter](https://github.com/Tichau/FileConverter) for every account (official MSI, signature and SHA-256 checked, 64-bit Windows, needs .NET Framework 4.8): convert and compress files from their right-click menu. Skipped if already installed | Fully |
| **CrapFixer** | Applies the recommended tweaks and dark theme, removes bloatware (Candy Crush, Skype, Bing News...) | Fully |
| **Edge** | Uninstalls Edge with its official uninstaller (started through a renamed process to get past the Windows 11 24H2 block), WebView2 kept | Fully |
| **File manager** | As chosen in **Options**. **RustyFiles** (Windows 11): installs it for the signed-in account (official installer, SHA-256 checked; skipped if already installed, it updates itself), makes it the file manager (folders, Win+E, File Explorer windows opened by other programs), starts it with Windows and puts it in File Explorer's place on the taskbar; **File Explorer (classic)** is added to the Start menu. **File Explorer**: gives all of this back to File Explorer if RustyFiles was in place (RustyFiles stays installed) | Fully |
| **Taskbar** | Pins what is chosen in **Taskbar**, in that order (by default File Explorer, Firefox, Command Prompt, PowerShell, Settings, Control Panel; the Windows pins are removed). Applied right away to the current session (previous pins are backed up), and for every account at sign-in | Fully |
| **Office** | Downloads Microsoft's official Click-to-Run installer (the links listed by [massgrave.dev](https://massgrave.dev/office_c2r_links), Microsoft signature checked): Microsoft 365 Apps by default, or Office 2024 / 2021, in the language of Windows (or the one chosen), 64-bit on 64-bit Windows. Then waits for the installation to finish | Fully |
| **Activation** | Optionally switches Windows Home to Pro first (restart, then run the app again). If Windows is not activated: installs the key provided, otherwise the OEM key stored in the BIOS (branded PCs) | Yes |

For CrapFixer, the app reads its `Wintweak2.ini` and `Winappx.ini` files directly and applies the entries
that are selected by default in CrapFixer. Updating the CrapFixer archive on the Nextcloud is therefore
enough to update the tweaks.

### Switching file manager

With RustyFiles, Windows' File Explorer stays available: **File Explorer (classic)** in the Start menu opens it on
“This PC” (or `explorer.exe ::{20D04FE0-3AEA-1069-A2D8-08002B30309D}`).

To switch from one to the other at any time, run the app again, keep only the **File manager** step, choose in
**Options**, then **Start** (turn off **Restart when done**, not needed here). Or in one line:

```bat
RoboConfigurator.exe -FileManager rustyfiles -Skip Ninite,BatteryHub,FileConverter,CrapFixer,Edge,Taskbar,Office,Activation
RoboConfigurator.exe -FileManager explorer -Skip Ninite,BatteryHub,FileConverter,CrapFixer,Edge,Taskbar,Office,Activation
```

The pin changes too if the taskbar was set by the app (it is then locked); otherwise, pin RustyFiles from the Start
menu. The choice applies to the account that runs the app. Without `-FileManager`, the app offers the file manager
already in place: a run with the default settings does not change it.

### When it's done

- **PC renaming** if a new name was chosen (applied on restart).
- **PC report** `Report-<name>-<date>.txt`, copied to the desktop: name, model, serial number, BIOS, Secure
  Boot, TPM, Windows version and activation, processor, memory, disks and free space, graphics card,
  network adapters (MAC / IP) and the result of each step.
- **Result page** `Result-<name>-<date>.html` on the desktop (on by default): what went well, what to check,
  the full report and a word of thanks. It opens in the browser right away, or after the restart if the PC restarts.
- **Clean-up** (on by default): the working folder `C:\RoboConfigurator` is deleted. It is kept if a step
  failed, so it can be resumed, unless **Clean up even if a step fails** is on (a copy of the log then stays on
  the desktop).
- **Restart** after 60 seconds (on by default), which can be cancelled or brought forward from the app.

## Recommended after the run

Robo's Ultimate Windows Configurator covers what every fresh install needs. To go further, these two free,
open-source tools are worth running afterwards:

| Tool | Author | Why |
|---|---|---|
| [**CrapFixer**](https://github.com/builtbybel/CrapFixer) | [@Belim](https://github.com/Belim) ([builtbybel](https://github.com/builtbybel)) | The app applies CrapFixer's *recommended* tweaks only. Open CrapFixer itself to review every other tweak and app, and pick what suits this PC. |
| [**optimizerDuck**](https://github.com/itsfatduck/optimizerDuck) | [@itsfatduck](https://github.com/itsfatduck) | Goes further on performance and privacy: services, startup apps, power settings, telemetry... |

> [!WARNING]
> Download them only from their official GitHub pages above, and create a restore point before applying
> anything you are unsure about.

## Language

The app, its log and the PC report are in **English**, or in **French** when Windows is in French. Use
`-Lang en` or `-Lang fr` to force one or the other.

## Command-line options

The options pre-fill the settings (from a command prompt or a shortcut):

```bat
RoboConfigurator.exe -Skip Office,Activation   :: turn steps off (Ninite, BatteryHub, FileConverter, CrapFixer, Edge, FileManager, Taskbar, Office, Activation)
RoboConfigurator.exe -FileManager rustyfiles   :: file manager (explorer or rustyfiles; by default the one already in place)
RoboConfigurator.exe -Apps 7zip,chrome,vlc     :: apps installed by Ninite (ninite.com identifiers)
RoboConfigurator.exe -Pins explorer,firefox,cmd,powershell   :: taskbar pins, left to right (explorer, firefox, chrome, notepadplusplus, cmd, powershell, terminal, settings, controlpanel)
RoboConfigurator.exe -AllTweaks                :: select ALL CrapFixer tweaks, not just the recommended ones
RoboConfigurator.exe -WindowsKey XXXXX-XXXXX-XXXXX-XXXXX-XXXXX   :: Windows key to install if not activated
RoboConfigurator.exe -Lang fr                  :: force the language (en or fr)
RoboConfigurator.exe -Edition Pro              :: Windows edition wanted for activation (Pro or Home)
RoboConfigurator.exe -ForceCleanUp             :: clean up the working folder even if a step fails
RoboConfigurator.exe -Reset                    :: forget the settings and completed steps, redo everything
RoboConfigurator.exe -Simulation               :: walk through the app without changing anything on the PC
RoboConfigurator.exe -Simulation -SimulateFail Edge,Activation:notdone   :: make steps fail on purpose (fail, download, restart, notdone)
```

In simulation, the download links are checked (nothing is downloaded) and the Edge and taskbar steps show what
they would do on this PC.

## Build

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1          # build only
powershell -ExecutionPolicy Bypass -File build.ps1 -Test    # build, unit tests and smoke test
powershell -ExecutionPolicy Bypass -File tests\sandbox.ps1   # real run of dist\RoboConfigurator.exe in Windows Sandbox
```

The script produces `dist\RoboConfigurator.exe` and stops if it grows past 4 MB. It uses the installed .NET SDK, or installs a local copy in
`%USERPROFILE%\.dotnet` (no administrator rights needed) if there is none.

- Source code: `src\RoboConfigurator` (C# / WPF, [WPF-UI](https://github.com/lepoco/wpfui) interface,
  dependencies embedded in the exe with [Costura](https://github.com/Fody/Costura)).
- Download links are at the top of `src\RoboConfigurator\Core\Payloads.cs`.
- For an exe that works **offline**, put the files in `payloads\` before building
  (see [payloads/README.md](payloads/README.md)).
- The Debug build does not ask for administrator rights: handy for testing the interface with `-Simulation`.

## Contributing

Bug reports, ideas and pull requests are welcome, in English or French. See [CONTRIBUTING.md](CONTRIBUTING.md)
and the [code of conduct](CODE_OF_CONDUCT.md).

## License

Robo's Ultimate Windows Configurator is free software, released under the [GNU General Public License v3.0](LICENSE).
You can use, study, share and modify it; modified versions you distribute must stay under the same licence and
come with their source code.

## Good to know

- **Requirements**: nothing to install. The app uses the .NET Framework 4.7.2+ that ships with Windows 10
  (1803 and later) and Windows 11; all libraries are embedded in the exe.
- **Session**: user settings (dark theme, taskbar...) apply to the account that runs the app. Run it from
  the session that will be used.
- **Files**: everything is downloaded to `C:\RoboConfigurator`, with a detailed log in `log.txt`
  (product keys are masked). The settings are
  saved there in `configuration.json` (Windows key included) so the run can be resumed.
- **Previous version**: the PowerShell script (`Configurator.ps1` + `Lancer.bat`, French only) is still
  available in [v1.3.0](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/tag/v1.3.0).
