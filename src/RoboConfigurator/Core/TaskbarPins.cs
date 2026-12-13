using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;

namespace RoboConfigurator.Core
{
    public sealed class TaskbarPin
    {
        private readonly string[] _name;

        private readonly string[] _linkPaths;

        private TaskbarPin(string id, string[] name, string[] linkPaths, string appUserModelId, string desktopAppId, string[] pinnedNames)
        {
            Id = id; _name = name; _linkPaths = linkPaths; AppUserModelId = appUserModelId; DesktopAppId = desktopAppId; PinnedNames = pinnedNames ?? new string[0];
        }

        /// <param name="linkPaths">Emplacements possibles selon la version de Windows : le premier qui existe sur le PC est épinglé.</param>
        public static TaskbarPin Link(string id, string en, string fr, params string[] linkPaths) =>
            new TaskbarPin(id, new[] { en, fr }, linkPaths, null, null, null);

        public static TaskbarPin Store(string id, string en, string fr, string aumid) =>
            new TaskbarPin(id, new[] { en, fr }, null, aumid, null, null);

        /// <param name="pinnedNames">Noms possibles du .lnk que Windows crée dans le dossier des épingles (selon la langue).</param>
        public static TaskbarPin Desktop(string id, string en, string fr, string desktopAppId, params string[] pinnedNames) =>
            new TaskbarPin(id, new[] { en, fr }, null, null, desktopAppId, pinnedNames);

        public string Id { get; }
        // Traduit à la lecture : le catalogue peut être créé avant la lecture de -Lang
        public string Name => Lang.T(_name[0], _name[1]);
        public string LinkPath => _linkPaths == null ? null
            : _linkPaths.FirstOrDefault(p => File.Exists(Environment.ExpandEnvironmentVariables(p))) ?? _linkPaths[0];
        public string AppUserModelId { get; }
        public string DesktopAppId { get; }
        public string[] PinnedNames { get; }

        /// <summary>Appli du Store : Windows ne crée pas de .lnk dans le dossier des épingles, elle ne peut pas être vérifiée.</summary>
        public bool IsStoreApp => AppUserModelId != null;

        public string ExpandedLinkPath => LinkPath == null ? null : Environment.ExpandEnvironmentVariables(LinkPath);

        public string XmlElement
        {
            get
            {
                if (AppUserModelId != null) return $"<taskbar:UWA AppUserModelID=\"{SecurityElement.Escape(AppUserModelId)}\" />";
                if (DesktopAppId != null) return $"<taskbar:DesktopApp DesktopApplicationID=\"{SecurityElement.Escape(DesktopAppId)}\" />";
                return $"<taskbar:DesktopApp DesktopApplicationLinkPath=\"{SecurityElement.Escape(LinkPath)}\" />";
            }
        }
    }

    public static class TaskbarPins
    {
        private const string UserPrograms = @"%APPDATA%\Microsoft\Windows\Start Menu\Programs";
        private const string CommonPrograms = @"%ALLUSERSPROFILE%\Microsoft\Windows\Start Menu\Programs";

        // Raccourcis relevés le 28/11/2026 sur Windows 11 (les noms des .lnk ne sont pas traduits : desktop.ini s'en charge)
        public static readonly TaskbarPin[] All =
        {
            TaskbarPin.Desktop("explorer", "File Explorer", "Explorateur de fichiers", "Microsoft.Windows.Explorer", "File Explorer", "Explorateur de fichiers"),
            TaskbarPin.Link("firefox", "Firefox", "Firefox", CommonPrograms + @"\Firefox.lnk"),
            TaskbarPin.Link("chrome", "Google Chrome", "Google Chrome", CommonPrograms + @"\Google Chrome.lnk"),
            TaskbarPin.Link("notepadplusplus", "Notepad++", "Notepad++", CommonPrograms + @"\Notepad++.lnk"),
            // L'invite de commandes reste juste avant PowerShell : les deux consoles côte à côte
            TaskbarPin.Link("cmd", "Command Prompt", "Invite de commandes", UserPrograms + @"\System Tools\Command Prompt.lnk"),
            // Profils récents de Windows 11 : « Windows PowerShell 5.1.lnk » pour tous les utilisateurs, plus de raccourci dans le profil
            TaskbarPin.Link("powershell", "Windows PowerShell", "Windows PowerShell", UserPrograms + @"\Windows PowerShell\Windows PowerShell.lnk",
                            CommonPrograms + @"\Windows PowerShell\Windows PowerShell 5.1.lnk", CommonPrograms + @"\Windows PowerShell\Windows PowerShell.lnk"),
            TaskbarPin.Store("terminal", "Windows Terminal", "Terminal Windows", "Microsoft.WindowsTerminal_8wekyb3d8bbwe!App"),
            TaskbarPin.Store("settings", "Settings", "Paramètres", "windows.immersivecontrolpanel_cw5n1h2txyewy!microsoft.windows.immersivecontrolpanel"),
            TaskbarPin.Link("controlpanel", "Control Panel", "Panneau de configuration", UserPrograms + @"\System Tools\Control Panel.lnk"),
        };

        public static readonly string[] Default = { "explorer", "firefox", "cmd", "powershell", "settings", "controlpanel" };

        public const string ExplorerId = "explorer";

        /// <summary>Raccourci créé par l'installateur de RustyFiles (Velopack, pour le compte seul).</summary>
        public static readonly TaskbarPin RustyFilesPin = TaskbarPin.Link(FileManagers.RustyFiles, "RustyFiles", "RustyFiles", UserPrograms + @"\rustyfiles.lnk");

        /// <summary>Épingles à poser : celle de l'Explorateur représente le gestionnaire de fichiers choisi.</summary>
        public static List<TaskbarPin> Resolve(IEnumerable<string> ids, string fileManager) =>
            Normalize(ids).Select(id => id == ExplorerId && fileManager == FileManagers.RustyFiles ? RustyFilesPin : Find(id)).ToList();

        /// <summary>
        /// Remplace l'épingle d'un gestionnaire de fichiers par celle de l'autre dans une disposition déjà écrite, sans toucher aux
        /// autres épingles ni à leur ordre. Renvoie la disposition telle quelle si elle n'en contient pas.
        /// </summary>
        public static string SwitchFileManager(string layout, string fileManager)
        {
            string explorer = Find(ExplorerId).XmlElement, rustyFiles = RustyFilesPin.XmlElement;
            return fileManager == FileManagers.RustyFiles ? layout.Replace(explorer, rustyFiles) : layout.Replace(rustyFiles, explorer);
        }

        public const string CustomPrefix = "lnk:";

        public static TaskbarPin Find(string id)
        {
            id = (id ?? "").Trim();
            if (id.StartsWith(CustomPrefix, StringComparison.OrdinalIgnoreCase)) return Custom(id.Substring(CustomPrefix.Length));
            return All.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        // Path.IsPathRooted accepte aussi « \x.lnk » et « C:x.lnk », relatifs au lecteur ou au dossier courant
        private static bool IsFullyQualified(string path) =>
            path.StartsWith(@"\\") || (path.Length > 2 && char.IsLetter(path[0]) && path[1] == ':' && (path[2] == '\\' || path[2] == '/'));

        public static TaskbarPin Custom(string path)
        {
            path = (path ?? "").Trim().Trim('"');
            if (!path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || path.IndexOfAny(Path.GetInvalidPathChars()) >= 0 || !IsFullyQualified(path)) return null;
            string name = Path.GetFileNameWithoutExtension(path);
            return TaskbarPin.Link(CustomPrefix + path, name, name, path);
        }

        public static string[] Normalize(IEnumerable<string> ids) =>
            (ids ?? new string[0]).Select(Find).Where(p => p != null).Select(p => p.Id).Distinct().ToArray();

        public static string Names(IEnumerable<string> ids) => string.Join(", ", Normalize(ids).Select(id => Find(id).Name));

        /// <summary>
        /// Disposition de la barre des tâches dans l'ordre donné. « Replace » retire les épingles par défaut de Windows (Edge, Store...).
        /// </summary>
        public static string Layout(IEnumerable<string> ids, string fileManager = FileManagers.Explorer) => Layout(Resolve(ids, fileManager));

        public static string Layout(IEnumerable<TaskbarPin> resolved)
        {
            var pins = resolved.Select(p => "        " + p.XmlElement);
            return
@"<?xml version=""1.0"" encoding=""utf-8""?>
<LayoutModificationTemplate
    xmlns=""http://schemas.microsoft.com/Start/2014/LayoutModification""
    xmlns:defaultlayout=""http://schemas.microsoft.com/Start/2014/FullDefaultLayout""
    xmlns:start=""http://schemas.microsoft.com/Start/2014/StartLayout""
    xmlns:taskbar=""http://schemas.microsoft.com/Start/2014/TaskbarLayout""
    Version=""1"">
  <CustomTaskbarLayoutCollection PinListPlacement=""Replace"">
    <defaultlayout:TaskbarLayout>
      <taskbar:TaskbarPinList>
" + string.Join("\r\n", pins) + @"
      </taskbar:TaskbarPinList>
    </defaultlayout:TaskbarLayout>
  </CustomTaskbarLayoutCollection>
</LayoutModificationTemplate>
";
        }

        /// <summary>Épingles dont le raccourci manque sur ce PC (appli pas installée) : Windows les ignorerait sans rien dire.</summary>
        public static List<TaskbarPin> MissingShortcuts(IEnumerable<string> ids) => MissingShortcuts(Normalize(ids).Select(Find));

        public static List<TaskbarPin> MissingShortcuts(IEnumerable<TaskbarPin> pins) =>
            pins.Where(p => p.LinkPath != null && !File.Exists(p.ExpandedLinkPath)).ToList();
    }

    /// <summary>Réglages d'apparence de la barre des tâches ; "" = laisser le réglage de Windows.</summary>
    public static class TaskbarLook
    {
        public const string Unchanged = "";
        public static readonly string[] Alignments = { Unchanged, "left", "center" };
        public static readonly string[] SearchModes = { Unchanged, "hidden", "icon", "box" };
        public static readonly string[] ShowHide = { Unchanged, "show", "hide" };

        public static string Normalize(string[] allowed, string value)
        {
            value = (value ?? "").Trim().ToLowerInvariant();
            return allowed.Contains(value) ? value : Unchanged;
        }

        private const string Advanced = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";

        public static List<RegistryChange> Changes(RunConfig config, bool isWin11)
        {
            var changes = new List<RegistryChange>();
            if (isWin11 && config.TaskbarAlignment != Unchanged)
                changes.Add(new RegistryChange(false, Advanced, "TaskbarAl", config.TaskbarAlignment == "left" ? 0 : 1));
            if (config.TaskbarSearch != Unchanged)
                changes.Add(new RegistryChange(false, @"Software\Microsoft\Windows\CurrentVersion\Search", "SearchboxTaskbarMode",
                                               Array.IndexOf(SearchModes, config.TaskbarSearch) - 1));
            if (config.TaskbarTaskView != Unchanged)
                changes.Add(new RegistryChange(false, Advanced, "ShowTaskViewButton", config.TaskbarTaskView == "show" ? 1 : 0));
            if (config.TaskbarWidgets != Unchanged)
            {
                // TaskbarDa est protégé par Windows (UCPD) depuis 24H2 : les widgets passent par la stratégie
                int? allow = config.TaskbarWidgets == "hide" ? 0 : (int?)null;
                changes.Add(isWin11 ? new RegistryChange(true, @"SOFTWARE\Policies\Microsoft\Dsh", "AllowNewsAndInterests", allow)
                                    : new RegistryChange(true, @"SOFTWARE\Policies\Microsoft\Windows\Windows Feeds", "EnableFeeds", allow));
            }
            return changes;
        }
    }

    public sealed class RegistryChange
    {
        public RegistryChange(bool machine, string key, string name, int? value) { Machine = machine; Key = key; Name = name; Value = value; }
        public bool Machine { get; }
        public string Key { get; }
        public string Name { get; }
        public int? Value { get; }
        public override string ToString() => $@"{(Machine ? "HKLM" : "HKCU")}\{Key}\{Name} = {(Value.HasValue ? Value.Value.ToString() : "-")}";
    }
}
