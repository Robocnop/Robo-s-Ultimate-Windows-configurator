using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace RoboConfigurator.Core
{
    /// <summary>Gestionnaire de fichiers du compte : l'Explorateur de Windows, ou RustyFiles à sa place.</summary>
    public static class FileManagers
    {
        public const string Explorer = "explorer";
        public const string RustyFiles = "rustyfiles";

        public static readonly string[] All = { Explorer, RustyFiles };

        /// <summary>"" -> Explorer ; null si inconnu.</summary>
        public static string Normalize(string value)
        {
            switch ((value ?? "").Trim().ToLowerInvariant())
            {
                case "": case "explorer": case "fileexplorer": return Explorer;
                case "rustyfiles": return RustyFiles;
                default: return null;
            }
        }

        public static string Display(string id) => id == RustyFiles ? "RustyFiles" : Lang.T("File Explorer", "Explorateur de fichiers");
    }

    /// <summary>
    /// RustyFiles (github.com/gelenmedya/rustyfiles), installé par Velopack pour le compte seul. Les clés écrites ici sont celles de son
    /// réglage « Définir comme gestionnaire de fichiers par défaut » (crates/rf-win/src/default_fm.rs, v1.2.1) : l'appli les reconnaît,
    /// les répare à chaque mise à jour et les retire à la désinstallation.
    /// </summary>
    public static class RustyFiles
    {
        public const string Classes = @"Software\Classes";
        private const string FolderOpen = @"Folder\shell\open";
        private const string FolderExplore = @"Folder\shell\explore";
        // Win+E
        private const string WinE = @"CLSID\{52205fd8-5dfb-447d-801a-d0b52f2e83e1}";
        private const string WinEVerb = WinE + @"\shell\opennewwindow";
        private const string DirectoryOpen = @"Directory\shell\open";

        public const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public const string RunValue = "rustyfiles";

        /// <summary>« Ce PC » : ouvert par son CLSID, l'Explorateur garde la fenêtre (RustyFiles ne récupère que les dossiers).</summary>
        public const string ThisPc = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";

        private static string LocalAppData => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        private static string AppData => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        /// <summary>L'exe que Velopack tient à jour (le rustyfiles.exe du dossier parent n'est qu'un lanceur).</summary>
        public static string ExePath => Path.Combine(LocalAppData, @"rustyfiles\current\rustyfiles.exe");

        public static string Exe() => File.Exists(ExePath) ? ExePath : null;

        public static string SettingsFile => Path.Combine(AppData, @"rustyfiles\settings.toml");

        public static string RunCommand(string exe) => $"\"{exe}\" --background";

        /// <summary>Raccourci du menu Démarrer vers l'Explorateur de Windows, nommé dans la langue de l'application.</summary>
        public static string ClassicExplorerLink(bool french) =>
            Path.Combine(AppData, @"Microsoft\Windows\Start Menu\Programs", french ? "Explorateur de fichiers (classique).lnk" : "File Explorer (classic).lnk");

        /// <summary>Tâche planifiée que RustyFiles crée avec sa valeur Run (« Démarrer avec Windows »).</summary>
        public static string SignInTask => $"rustyfiles start ({Environment.UserName})";

        private static string Command(string classes, string verb)
        {
            using (var key = Registry.CurrentUser.OpenSubKey($@"{classes}\{verb}\command")) return key?.GetValue("") as string;
        }

        private static bool Ours(string command) => command != null && command.IndexOf("rustyfiles", StringComparison.OrdinalIgnoreCase) >= 0;

        public static bool IsDefault(string classes = Classes) => Ours(Command(classes, FolderOpen));

        /// <summary>
        /// Commande d'un autre programme qui ouvre les dossiers du disque (Directory\shell, prioritaire sur Folder\shell) : RustyFiles
        /// ne la remplace pas de lui-même, l'étape non plus. null s'il n'y en a pas.
        /// </summary>
        public static string OtherFolderHandler(string classes = Classes)
        {
            string verb;
            using (var shell = Registry.CurrentUser.OpenSubKey($@"{classes}\Directory\shell")) verb = shell?.GetValue("") as string;
            if (string.IsNullOrWhiteSpace(verb)) verb = "open";
            string command = Command(classes, $@"Directory\shell\{verb}");
            return command == null || Ours(command) ? null : command;
        }

        // DelegateExecute vide : sans lui, le verbe de HKLM (celui de l'Explorateur) l'emporte
        private static void SetCommand(RegistryKey root, string verb, string command)
        {
            using (var key = root.CreateSubKey(verb + @"\command"))
            {
                key.SetValue("", command, RegistryValueKind.String);
                key.SetValue("DelegateExecute", "", RegistryValueKind.String);
            }
        }

        public static void SetDefault(string exe, string classes = Classes)
        {
            using (var root = Registry.CurrentUser.CreateSubKey(classes))
            {
                SetCommand(root, FolderOpen, $"\"{exe}\" \"%1\"");
                SetCommand(root, FolderExplore, $"\"{exe}\" \"%1\"");
                SetCommand(root, WinEVerb, $"\"{exe}\"");
            }
        }

        private static string FolderHandlerBackup(string classes) =>
            (classes.EndsWith(@"\Classes", StringComparison.OrdinalIgnoreCase) ? classes.Substring(0, classes.Length - 8) : classes) + @"\rustyfiles\FolderHandlerBackup";

        /// <summary>
        /// Rend les dossiers et Win+E à l'Explorateur. Seules les clés qui lancent RustyFiles sont retirées ; si RustyFiles avait pris
        /// la place du Directory\shell d'un autre programme, celui-ci est remis depuis sa sauvegarde. Renvoie les clés retirées.
        /// </summary>
        public static string[] RemoveDefault(string classes = Classes)
        {
            var removed = new List<string>();
            using (var root = Registry.CurrentUser.CreateSubKey(classes))
            {
                foreach (var verb in new[] { FolderOpen, FolderExplore })
                    if (Ours(Command(classes, verb))) { root.DeleteSubKeyTree(verb, false); removed.Add(verb); }
                if (Ours(Command(classes, WinEVerb))) { root.DeleteSubKeyTree(WinE, false); removed.Add(WinE); }

                using (var backup = Registry.CurrentUser.OpenSubKey(FolderHandlerBackup(classes)))
                {
                    if (backup?.GetValue("Saved") != null && Ours(Command(classes, DirectoryOpen)))
                    {
                        string open = backup.GetValue("OpenCommand") as string ?? "", shellDefault = backup.GetValue("ShellDefault") as string ?? "";
                        if (open.Length == 0) root.DeleteSubKeyTree(DirectoryOpen, false);
                        else using (var key = root.CreateSubKey(DirectoryOpen + @"\command"))
                        {
                            key.SetValue("", open, RegistryValueKind.String);
                            key.DeleteValue("DelegateExecute", false);
                        }
                        using (var shell = root.CreateSubKey(@"Directory\shell"))
                        {
                            if (shellDefault.Length == 0) shell.DeleteValue("", false);
                            else shell.SetValue("", shellDefault, RegistryValueKind.String);
                        }
                        removed.Add(DirectoryOpen);
                    }
                }
            }
            if (removed.Contains(DirectoryOpen)) Registry.CurrentUser.DeleteSubKeyTree(FolderHandlerBackup(classes), false);
            return removed.ToArray();
        }

        private static readonly Regex TableHeader = new Regex(@"^\s*\[", RegexOptions.Compiled);

        /// <summary>
        /// Met <paramref name="key"/> = true/false parmi les clés de premier niveau d'un settings.toml (avant la première [table]),
        /// sans toucher au reste : RustyFiles relit le fichier valeur par valeur et ignore ce qu'il ne comprend pas.
        /// </summary>
        public static string SetSetting(string toml, string key, bool value)
        {
            string newLine = toml.Contains("\r\n") ? "\r\n" : "\n";
            var lines = toml.Length == 0 ? new List<string>() : toml.Replace("\r\n", "\n").Split('\n').ToList();
            if (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
            string line = $"{key} = {(value ? "true" : "false")}";
            var pattern = new Regex($@"^\s*{Regex.Escape(key)}\s*=");
            int firstTable = lines.FindIndex(l => TableHeader.IsMatch(l));
            int end = firstTable < 0 ? lines.Count : firstTable;
            int index = lines.FindIndex(0, end, l => pattern.IsMatch(l));
            if (index >= 0) lines[index] = line;
            else lines.Insert(end, line);
            return string.Join(newLine, lines) + newLine;
        }

        /// <summary>Valeur d'un booléen de premier niveau d'un settings.toml ; null si absent.</summary>
        public static bool? ReadSetting(string toml, string key)
        {
            var pattern = new Regex($@"^\s*{Regex.Escape(key)}\s*=\s*(true|false)\s*(#.*)?$");
            foreach (string l in toml.Replace("\r\n", "\n").Split('\n'))
            {
                if (TableHeader.IsMatch(l)) break;
                var m = pattern.Match(l);
                if (m.Success) return m.Groups[1].Value == "true";
            }
            return null;
        }

        /// <summary>
        /// Lu par RustyFiles à son démarrage : il doit être arrêté avant, sinon il garde le réglage qu'il a en mémoire.
        /// <paramref name="background"/> null = laisser la valeur actuelle.
        /// </summary>
        public static void WriteSettings(string file, bool catchExplorer, bool? background)
        {
            string text = File.Exists(file) ? File.ReadAllText(file).TrimStart('﻿') : "";
            text = SetSetting(text, "catch_explorer_windows", catchExplorer);
            if (background.HasValue) text = SetSetting(text, "run_in_background", background.Value);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            // Remplacé d'un coup : RustyFiles ne doit jamais lire un fichier à moitié écrit
            string temp = file + ".robo.tmp";
            File.WriteAllText(temp, text, new UTF8Encoding(false));
            if (File.Exists(file)) File.Replace(temp, file, null);
            else File.Move(temp, file);
        }
    }
}
