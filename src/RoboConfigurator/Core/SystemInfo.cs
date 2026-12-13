using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace RoboConfigurator.Core
{
    public sealed class OemKey
    {
        public OemKey(string key, string description) { Key = key; Description = description; }
        public string Key { get; }
        public string Description { get; }
    }

    public static class SystemInfo
    {
        private const string WindowsAppId = "55c92734-d682-4d71-983e-d6ec3f16059f";

        public static IEnumerable<ManagementObject> Wmi(string query, string scope = @"root\cimv2")
        {
            using (var searcher = new ManagementObjectSearcher(scope, query))
                foreach (ManagementObject o in searcher.Get()) yield return o;
        }

        public static string Str(object value) => value?.ToString().Trim() ?? "";

        /// <summary>Chemin complet d'un programme de System32 : ne dépend pas du PATH, qu'un autre programme pourrait précéder.</summary>
        public static string SystemExe(string name) => Path.Combine(Environment.SystemDirectory, name);

        public static string WindowsExe(string name) => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), name);

        public static int BuildNumber => Environment.OSVersion.Version.Build;
        public static bool IsWin11 => BuildNumber >= 22000;

        public static string WindowsCaption()
        {
            string caption = Str(Wmi("SELECT Caption FROM Win32_OperatingSystem").First()["Caption"]);
            string display = Str(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion", "DisplayVersion", ""));
            return $"{caption.Replace("Microsoft ", "")} {display}".Trim();
        }

        public static string Model()
        {
            var cs = Wmi("SELECT Manufacturer, Model FROM Win32_ComputerSystem").First();
            return $"{Str(cs["Manufacturer"])} {Str(cs["Model"])}".Trim();
        }

        public static OemKey GetOemKey()
        {
            try
            {
                var svc = Wmi("SELECT OA3xOriginalProductKey, OA3xOriginalProductKeyDescription FROM SoftwareLicensingService").First();
                string key = Str(svc["OA3xOriginalProductKey"]);
                return key.Length > 0 ? new OemKey(key, Str(svc["OA3xOriginalProductKeyDescription"])) : null;
            }
            catch (Exception) { return null; }
        }

        public static bool IsWindowsActivated() =>
            Wmi($"SELECT LicenseStatus FROM SoftwareLicensingProduct WHERE ApplicationID='{WindowsAppId}' AND PartialProductKey IS NOT NULL")
                .Any(p => Convert.ToUInt32(p["LicenseStatus"]) == 1);

        public static void RenameComputer(string newName)
        {
            var scope = new ManagementScope(@"root\cimv2", new ConnectionOptions { EnablePrivileges = true });
            using (var searcher = new ManagementObjectSearcher(scope, new ObjectQuery("SELECT * FROM Win32_ComputerSystem")))
            {
                var cs = searcher.Get().Cast<ManagementObject>().First();
                var input = cs.GetMethodParameters("Rename");
                input["Name"] = newName;
                uint code = Convert.ToUInt32(cs.InvokeMethod("Rename", input, null)["ReturnValue"]);
                if (code != 0) throw new Exception(Lang.T($"Windows refused the rename (code {code})", $"Windows a refusé le renommage (code {code})"));
            }
        }

        [DllImport("kernel32.dll")]
        private static extern bool GetFirmwareType(out uint firmwareType);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool MoveFileEx(string existingFileName, string newFileName, int flags);

        /// <summary>Supprime un fichier ou un dossier vide au prochain démarrage (s'il est en cours d'utilisation).</summary>
        public static void DeleteAtReboot(string path)
        {
            const int MOVEFILE_DELAY_UNTIL_REBOOT = 4;
            MoveFileEx(path, null, MOVEFILE_DELAY_UNTIL_REBOOT);
        }

        public static string SecureBoot()
        {
            if (GetFirmwareType(out uint type) && type == 1) return Lang.T("not supported (legacy BIOS)", "non pris en charge (BIOS hérité)");
            object value = Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\SecureBoot\State", "UEFISecureBootEnabled", null);
            if (value == null) return Lang.T("unknown", "inconnu");
            return Convert.ToInt32(value) == 1 ? Lang.T("enabled", "activé") : Lang.T("disabled", "désactivé");
        }

        /// <summary>Édition installée (registre EditionID) : Core = Famille, Professional = Pro, etc.</summary>
        public static string EditionId() =>
            Str(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion", "EditionID", ""));

        /// <summary>Compte de la session ouverte (propriétaire de explorer.exe), « DOMAINE\nom », ou null si introuvable.</summary>
        public static string SessionUser()
        {
            foreach (var p in Wmi("SELECT Handle FROM Win32_Process WHERE Name = 'explorer.exe'"))
            {
                var owner = new object[2];
                if (Convert.ToUInt32(p.InvokeMethod("GetOwner", owner)) == 0 && owner[0] != null) return $"{owner[1]}\\{owner[0]}";
            }
            return null;
        }

        /// <summary>Compte qui fait tourner l'application, « DOMAINE\nom ».</summary>
        public static string ProcessUser => $"{Environment.UserDomainName}\\{Environment.UserName}";

        /// <summary>Windows Sandbox ouvre toujours la session WDAGUtilityAccount.</summary>
        public static bool IsWindowsSandbox(string userName) => string.Equals(userName, "WDAGUtilityAccount", StringComparison.OrdinalIgnoreCase);

        public static bool IsWindowsSandbox() => IsWindowsSandbox(Environment.UserName);

        /// <summary>Étapes impossibles dans Windows Sandbox, relevées lors d'un test réel ; null si l'étape peut y tourner.</summary>
        public static string SandboxSkipReason(string step)
        {
            // Fichiers système en lecture seule, partagés avec l'hôte : la désinstallation échoue (0xEA) jusqu'au délai de 10 min
            if (step == StepNames.Edge)
                return Lang.T("Skipped in Windows Sandbox: Edge's files cannot be deleted there", "Passée dans Windows Sandbox : les fichiers d'Edge ne peuvent pas y être supprimés");
            // Ni VBScript (slmgr.vbs) ni service de licence
            if (step == StepNames.Activation)
                return Lang.T("Skipped in Windows Sandbox: it has no Windows licensing", "Passée dans Windows Sandbox : elle n'a pas de gestion des licences Windows");
            return null;
        }

        public static bool IsAdministrator() =>
            new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent())
                .IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);

        public static bool IsHomeEdition(string editionId) => editionId.StartsWith("Core", StringComparison.OrdinalIgnoreCase);
        public static bool IsProEdition(string editionId) => editionId.StartsWith("Professional", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Lance un programme sans fenêtre ; sa sortie et un code de retour non nul vont au journal.
        /// Au-delà de <paramref name="timeout"/>, le programme et ses enfants sont arrêtés et une <see cref="TimeoutException"/> est levée.
        /// </summary>
        public static int Run(string file, string arguments, Action<string> onLine = null, string display = null, TimeSpan? timeout = null)
        {
            display = display ?? $"{Path.GetFileName(file)} {arguments}";
            int code = RunCore(file, arguments, onLine, display, timeout, out TimeSpan elapsed);
            if (code != 0)
                Log.Info(Lang.T($"{display} returned code {code} (0x{code:X8}) after {elapsed.TotalSeconds:0.#} s",
                                $"{display} a renvoyé le code {code} (0x{code:X8}) après {elapsed.TotalSeconds:0.#} s"));
            return code;
        }

        private static int RunCore(string file, string arguments, Action<string> onLine, string display, TimeSpan? timeout, out TimeSpan elapsed)
        {
            var start = DateTime.Now;
            var oem = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            var psi = new ProcessStartInfo(file, arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = oem,
                StandardErrorEncoding = oem,
            };
            using (var p = new Process { StartInfo = psi })
            {
                DataReceivedEventHandler handler = (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Data)) (onLine ?? Log.Info)(e.Data.Trim());
                };
                p.OutputDataReceived += handler;
                p.ErrorDataReceived += handler;
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                WaitOrKill(p, display, timeout);
                // Sans argument : attend aussi la fin de la lecture de la sortie
                p.WaitForExit();
                elapsed = DateTime.Now - start;
                return p.ExitCode;
            }
        }

        /// <summary>Lance un programme avec sa fenêtre (installateur, script) et attend sa fermeture.</summary>
        public static int RunVisible(string file, string arguments = "", TimeSpan? timeout = null)
        {
            var start = DateTime.Now;
            string name = Path.GetFileName(file);
            using (var p = Process.Start(new ProcessStartInfo(file, arguments) { UseShellExecute = true }))
            {
                WaitOrKill(p, name, timeout);
                Log.Info(Lang.T($"{name} closed with code {p.ExitCode} (0x{p.ExitCode:X8}) after {(DateTime.Now - start).TotalSeconds:0} s",
                                $"{name} s'est fermé avec le code {p.ExitCode} (0x{p.ExitCode:X8}) après {(DateTime.Now - start).TotalSeconds:0} s"));
                return p.ExitCode;
            }
        }

        private static void WaitOrKill(Process p, string display, TimeSpan? timeout)
        {
            if (timeout == null) { p.WaitForExit(); return; }
            if (p.WaitForExit((int)Math.Min(int.MaxValue, timeout.Value.TotalMilliseconds))) return;
            string minutes = $"{timeout.Value.TotalMinutes:0.#}";
            Log.Error(Lang.T($"{display}: still running after {minutes} min, it is stopped (with the programs it started)",
                             $"{display} : toujours en cours après {minutes} min, il est arrêté (avec les programmes qu'il a lancés)"));
            KillTree(p);
            throw new TimeoutException(Lang.T($"{display} did not finish within {minutes} min", $"{display} ne s'est pas terminé en {minutes} min"));
        }

        /// <summary>Arrête le processus et ses enfants (taskkill /T) ; .NET Framework ne sait arrêter que le processus lui-même.</summary>
        private static void KillTree(Process p)
        {
            try
            {
                var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "taskkill.exe"), $"/PID {p.Id} /T /F") { UseShellExecute = false, CreateNoWindow = true };
                using (var kill = Process.Start(psi)) kill.WaitForExit(30000);
            }
            catch (Exception) { }
            try { if (!p.HasExited) p.Kill(); } catch (Exception) { }
            p.WaitForExit(10000);
        }

        /// <summary>
        /// Cible d'un raccourci .lnk, avec ses arguments (« chemin|arguments », chemin en minuscules et sans variables),
        /// ou null s'il ne peut pas être lu. Lu par WScript.Shell, présent sur tout Windows.
        /// </summary>
        public static string ShortcutTarget(string lnk)
        {
            object shell = null, shortcut = null;
            try
            {
                var type = Type.GetTypeFromProgID("WScript.Shell");
                if (type == null || !File.Exists(lnk)) return null;
                shell = Activator.CreateInstance(type);
                shortcut = type.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                string Get(string name) => shortcut.GetType().InvokeMember(name, System.Reflection.BindingFlags.GetProperty, null, shortcut, null) as string ?? "";
                string target = Get("TargetPath");
                if (target.Length == 0) return null;
                try { target = Path.GetFullPath(Environment.ExpandEnvironmentVariables(target)); } catch (Exception) { }
                return target.ToLowerInvariant() + "|" + Get("Arguments").Trim();
            }
            catch (Exception) { return null; }
            finally
            {
                if (shortcut != null && System.Runtime.InteropServices.Marshal.IsComObject(shortcut)) System.Runtime.InteropServices.Marshal.ReleaseComObject(shortcut);
                if (shell != null && System.Runtime.InteropServices.Marshal.IsComObject(shell)) System.Runtime.InteropServices.Marshal.ReleaseComObject(shell);
            }
        }

        /// <summary>Crée un raccourci .lnk par WScript.Shell ; lève une exception en cas d'échec.</summary>
        public static void CreateShortcut(string lnk, string target, string workingDirectory, string description, string arguments = null, string iconLocation = null)
        {
            object shell = null, shortcut = null;
            try
            {
                var type = Type.GetTypeFromProgID("WScript.Shell") ?? throw new InvalidOperationException("WScript.Shell unavailable");
                Directory.CreateDirectory(Path.GetDirectoryName(lnk));
                shell = Activator.CreateInstance(type);
                shortcut = type.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                void SetValue(string name, string value) => shortcut.GetType().InvokeMember(name, System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { value });
                SetValue("TargetPath", target);
                SetValue("WorkingDirectory", workingDirectory);
                SetValue("Description", description);
                if (arguments != null) SetValue("Arguments", arguments);
                if (iconLocation != null) SetValue("IconLocation", iconLocation);
                shortcut.GetType().InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally
            {
                if (shortcut != null && System.Runtime.InteropServices.Marshal.IsComObject(shortcut)) System.Runtime.InteropServices.Marshal.ReleaseComObject(shortcut);
                if (shell != null && System.Runtime.InteropServices.Marshal.IsComObject(shell)) System.Runtime.InteropServices.Marshal.ReleaseComObject(shell);
            }
        }

        /// <summary>Exécute une commande Windows PowerShell 5.1 (toujours présent) sans fenêtre.</summary>
        public static int PowerShell(string command, Action<string> onLine = null, TimeSpan? timeout = null)
        {
            string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes("$ProgressPreference='SilentlyContinue'; " + command));
            return Run(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"), $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand {encoded}", onLine,
                       display: Lang.T($"PowerShell “{command}”", $"PowerShell « {command} »"), timeout: timeout ?? TimeSpan.FromMinutes(5));
        }
    }
}
