using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using Microsoft.Win32;
using RoboConfigurator.Core;
using Xunit;

namespace RoboConfigurator.Tests
{
    public class FileManagerTests : IDisposable
    {
        // Clé à part, jamais Software\Classes : les tests ne changent pas le gestionnaire de fichiers du PC
        private readonly string _root = $@"Software\RoboConfigurator-tests-{System.Diagnostics.Process.GetCurrentProcess().Id}";
        private string Classes => _root + @"\Classes";

        public void Dispose()
        {
            Registry.CurrentUser.DeleteSubKeyTree(_root, false);
            Lang.Set("en");
        }

        private string Command(string verb)
        {
            using (var key = Registry.CurrentUser.OpenSubKey($@"{Classes}\{verb}\command")) return key?.GetValue("") as string;
        }

        private void SetCommand(string verb, string command)
        {
            using (var key = Registry.CurrentUser.CreateSubKey($@"{Classes}\{verb}\command")) key.SetValue("", command);
        }

        [Fact]
        public void Normalize_AcceptsKnownNames()
        {
            Assert.Equal(FileManagers.Explorer, FileManagers.Normalize(null));
            Assert.Equal(FileManagers.Explorer, FileManagers.Normalize(" Explorer "));
            Assert.Equal(FileManagers.RustyFiles, FileManagers.Normalize("RustyFiles"));
            Assert.Null(FileManagers.Normalize("files"));
        }

        [Fact]
        public void Options_FileManager()
        {
            Assert.Null(Options.Parse(new string[0]).FileManager);
            var o = Options.Parse(new[] { "-FileManager", "RUSTYFILES" });
            Assert.Empty(o.Errors);
            Assert.Equal(FileManagers.RustyFiles, o.FileManager);

            o = Options.Parse(new[] { "-FileManager", "nautilus" });
            Assert.Single(o.Errors);
            Assert.Null(o.FileManager);

            o = Options.Parse(new[] { "-FileManager" });
            Assert.Single(o.Errors);
            Assert.Null(o.FileManager);
        }

        [Fact]
        public void RunConfig_FileManagerRoundTrip_AndOldConfigsKeepFileExplorer()
        {
            using (var dir = new TempDir())
            {
                new RunConfig { FileManager = FileManagers.RustyFiles }.Save(dir.File("c.json"));
                Assert.Equal(FileManagers.RustyFiles, RunConfig.Load(dir.File("c.json")).FileManager);

                // Configuration d'avant la v2.9.0 : ni l'étape ni le réglage
                File.WriteAllText(dir.File("old.json"), "{\"Steps\":[\"Taskbar\"]}");
                var old = RunConfig.Load(dir.File("old.json"));
                Assert.Equal(FileManagers.Explorer, old.FileManager);
                Assert.False(old.Has(StepNames.FileManager));

                File.WriteAllText(dir.File("unknown.json"), "{\"FileManager\":\"x\"}");
                Assert.Equal(FileManagers.Explorer, RunConfig.Load(dir.File("unknown.json")).FileManager);
            }
        }

        [Fact]
        public void Step_RunsRightBeforeTheTaskbar()
        {
            Assert.Equal(Array.IndexOf(StepNames.All, StepNames.Taskbar) - 1, Array.IndexOf(StepNames.All, StepNames.FileManager));
            Assert.Contains(StepNames.FileManager, new RunConfig().Steps);
            Assert.Equal(FileManagers.Explorer, new RunConfig().FileManager);
            Lang.Set("fr");
            Assert.Equal("Gestionnaire de fichiers", StepNames.Display(StepNames.FileManager));
            Lang.Set("en");
            Assert.Equal("File manager", StepNames.Display(StepNames.FileManager));
            Assert.Null(SystemInfo.SandboxSkipReason(StepNames.FileManager));
        }

        [Fact]
        public void SwitchingFileManager_IsNotSkippedAsAlreadyDone()
        {
            Assert.Equal("FileManager:rustyfiles", StepNames.StateKey(StepNames.FileManager, FileManagers.RustyFiles));
            Assert.Equal(StepNames.Taskbar, StepNames.StateKey(StepNames.Taskbar, FileManagers.RustyFiles));
            using (var dir = new TempDir())
            {
                var state = new StepState(dir.File("etapes-terminees.txt"));
                state.MarkDone(StepNames.StateKey(StepNames.FileManager, FileManagers.Explorer));
                var config = new RunConfig { Steps = new[] { StepNames.FileManager }, FileManager = FileManagers.RustyFiles, CleanUp = false };
                config.Save(dir.File("configuration.json"));
                var items = EngineSimulationTests.Items();

                new Engine(config, dir.Path, dir.File("configuration.json"), state, null, true, items).Run();

                Assert.NotEqual(StepStatus.AlreadyDone, items[StepNames.FileManager].Status);
                Assert.True(state.IsDone(StepNames.StateKey(StepNames.FileManager, FileManagers.RustyFiles)));
                // Retour à l'Explorateur, puis de nouveau RustyFiles : chaque changement est refait
                Assert.False(state.IsDone(StepNames.StateKey(StepNames.FileManager, FileManagers.Explorer)));
                config.FileManager = FileManagers.Explorer;
                new Engine(config, dir.Path, dir.File("configuration.json"), state, null, true, items = EngineSimulationTests.Items()).Run();
                Assert.NotEqual(StepStatus.AlreadyDone, items[StepNames.FileManager].Status);
                Assert.False(state.IsDone(StepNames.StateKey(StepNames.FileManager, FileManagers.RustyFiles)));
            }
        }

        [Fact]
        public void Payload_OnlyForRustyFiles_PinnedAndChecked()
        {
            Assert.Null(Payloads.ForStep(StepNames.FileManager, new RunConfig()));
            var payload = Payloads.ForStep(StepNames.FileManager, new RunConfig { FileManager = FileManagers.RustyFiles });
            Assert.NotNull(payload);
            foreach (var p in new[] { Payloads.RustyFiles, Payloads.RustyFilesArm64 })
            {
                Assert.StartsWith($"https://github.com/gelenmedya/rustyfiles/releases/download/v{Payloads.RustyFilesVersion}/", p.Url);
                Assert.Equal(64, p.Sha256.Length);
                Assert.EndsWith(".exe", p.File);
            }
            Assert.Same(Payloads.RustyFiles, Payloads.RustyFilesFor(Architecture.X64));
            Assert.Same(Payloads.RustyFilesArm64, Payloads.RustyFilesFor(Architecture.Arm64));
            Assert.NotEqual(Payloads.RustyFiles.File, Payloads.RustyFilesArm64.File);
        }

        private static readonly XNamespace Taskbar = "http://schemas.microsoft.com/Start/2014/TaskbarLayout";

        private static XElement[] PinElements(string layout) =>
            XDocument.Parse(layout).Descendants(Taskbar + "TaskbarPinList").Single().Elements().ToArray();

        [Fact]
        public void Layout_RustyFilesTakesFileExplorersPlace()
        {
            var pins = PinElements(TaskbarPins.Layout(TaskbarPins.Default, FileManagers.RustyFiles));
            Assert.Equal(TaskbarPins.Default.Length, pins.Length);
            Assert.Equal(@"%APPDATA%\Microsoft\Windows\Start Menu\Programs\rustyfiles.lnk", (string)pins[0].Attribute("DesktopApplicationLinkPath"));
            Assert.DoesNotContain(pins, p => (string)p.Attribute("DesktopApplicationID") == "Microsoft.Windows.Explorer");
            Assert.Equal(TaskbarPins.Layout(TaskbarPins.Default), TaskbarPins.Layout(TaskbarPins.Default, FileManagers.Explorer));
            Assert.Equal("RustyFiles", TaskbarPins.Resolve(new[] { "explorer" }, FileManagers.RustyFiles).Single().Name);
        }

        [Fact]
        public void SwitchFileManager_ReplacesOnlyThatPin_BothWays()
        {
            var ids = new[] { "firefox", "explorer", "cmd" };
            string explorer = TaskbarPins.Layout(ids), rustyFiles = TaskbarPins.Layout(ids, FileManagers.RustyFiles);
            Assert.Equal(rustyFiles, TaskbarPins.SwitchFileManager(explorer, FileManagers.RustyFiles));
            Assert.Equal(explorer, TaskbarPins.SwitchFileManager(rustyFiles, FileManagers.Explorer));
            Assert.Equal(rustyFiles, TaskbarPins.SwitchFileManager(rustyFiles, FileManagers.RustyFiles));

            string none = TaskbarPins.Layout(new[] { "firefox", "cmd" });
            Assert.Equal(none, TaskbarPins.SwitchFileManager(none, FileManagers.RustyFiles));
        }

        [Fact]
        public void SetSetting_ReplacesOrAddsATopLevelKeyOnly()
        {
            string toml = "accent_color = \"\"\r\ncatch_explorer_windows = false\r\n\r\n[columns]\r\ncatch_explorer_windows = false\r\n";
            string set = RustyFiles.SetSetting(toml, "catch_explorer_windows", true);
            Assert.Equal("accent_color = \"\"\r\ncatch_explorer_windows = true\r\n\r\n[columns]\r\ncatch_explorer_windows = false\r\n", set);
            Assert.True(RustyFiles.ReadSetting(set, "catch_explorer_windows"));

            // Absente : ajoutée avant la première table, pas dedans
            string added = RustyFiles.SetSetting("theme = \"dark\"\n[columns]\nsize = true\n", "run_in_background", true);
            Assert.Equal("theme = \"dark\"\nrun_in_background = true\n[columns]\nsize = true\n", added);

            Assert.Equal("run_in_background = false\n", RustyFiles.SetSetting("", "run_in_background", false));
            Assert.Null(RustyFiles.ReadSetting("[columns]\ncatch_explorer_windows = true\n", "catch_explorer_windows"));
        }

        [Fact]
        public void WriteSettings_CreatesOrUpdatesTheFile()
        {
            using (var dir = new TempDir())
            {
                string file = Path.Combine(dir.Path, @"rustyfiles\settings.toml");
                RustyFiles.WriteSettings(file, catchExplorer: true, background: true);
                string text = File.ReadAllText(file);
                Assert.True(RustyFiles.ReadSetting(text, "catch_explorer_windows"));
                Assert.True(RustyFiles.ReadSetting(text, "run_in_background"));

                File.WriteAllText(file, "\uFEFFstarts = 3\nrun_in_background = true\ncatch_explorer_windows = true\n[columns]\nsize = true\n");
                RustyFiles.WriteSettings(file, catchExplorer: false, background: null);
                text = File.ReadAllText(file);
                Assert.Equal("starts = 3\nrun_in_background = true\ncatch_explorer_windows = false\n[columns]\nsize = true\n", text);
                Assert.False(File.Exists(file + ".robo.tmp"));
            }
        }

        [Fact]
        public void SetDefault_ThenRemoveDefault_LeavesNothingOfRustyFiles()
        {
            const string exe = @"C:\Users\x\AppData\Local\rustyfiles\current\rustyfiles.exe";
            Assert.False(RustyFiles.IsDefault(Classes));
            RustyFiles.SetDefault(exe, Classes);
            Assert.True(RustyFiles.IsDefault(Classes));
            Assert.Equal($"\"{exe}\" \"%1\"", Command(@"Folder\shell\open"));
            Assert.Equal($"\"{exe}\" \"%1\"", Command(@"Folder\shell\explore"));
            Assert.Equal($"\"{exe}\"", Command(@"CLSID\{52205fd8-5dfb-447d-801a-d0b52f2e83e1}\shell\opennewwindow"));
            using (var key = Registry.CurrentUser.OpenSubKey($@"{Classes}\Folder\shell\open\command")) Assert.Equal("", key.GetValue("DelegateExecute"));

            var removed = RustyFiles.RemoveDefault(Classes);
            Assert.Equal(3, removed.Length);
            Assert.False(RustyFiles.IsDefault(Classes));
            Assert.Null(Command(@"Folder\shell\explore"));
            Assert.Null(Registry.CurrentUser.OpenSubKey($@"{Classes}\CLSID\{{52205fd8-5dfb-447d-801a-d0b52f2e83e1}}"));
            Assert.Empty(RustyFiles.RemoveDefault(Classes));
        }

        [Fact]
        public void RemoveDefault_LeavesAnotherProgramsKeysAlone()
        {
            SetCommand(@"Folder\shell\open", "\"C:\\Tools\\OtherManager.exe\" \"%1\"");
            Assert.False(RustyFiles.IsDefault(Classes));
            Assert.Empty(RustyFiles.RemoveDefault(Classes));
            Assert.Equal("\"C:\\Tools\\OtherManager.exe\" \"%1\"", Command(@"Folder\shell\open"));
        }

        [Fact]
        public void OtherFolderHandler_IsSeen_AndGivenBackIfRustyFilesHadTakenItsPlace()
        {
            Assert.Null(RustyFiles.OtherFolderHandler(Classes));
            SetCommand(@"Directory\shell\open", "\"E:\\fpilot\\FPilot.exe\" \"%1\"");
            Assert.Equal("\"E:\\fpilot\\FPilot.exe\" \"%1\"", RustyFiles.OtherFolderHandler(Classes));

            // Ce que fait « utiliser RustyFiles quand même » dans RustyFiles : sauvegarde, puis sa commande à la place
            using (var backup = Registry.CurrentUser.CreateSubKey(_root + @"\rustyfiles\FolderHandlerBackup"))
            {
                backup.SetValue("ShellDefault", "");
                backup.SetValue("OpenCommand", "\"E:\\fpilot\\FPilot.exe\" \"%1\"");
                backup.SetValue("Saved", "1");
            }
            SetCommand(@"Directory\shell\open", "\"C:\\x\\rustyfiles.exe\" \"%1\"");
            Assert.Null(RustyFiles.OtherFolderHandler(Classes));

            Assert.Contains(@"Directory\shell\open", RustyFiles.RemoveDefault(Classes));
            Assert.Equal("\"E:\\fpilot\\FPilot.exe\" \"%1\"", Command(@"Directory\shell\open"));
            Assert.Null(Registry.CurrentUser.OpenSubKey(_root + @"\rustyfiles\FolderHandlerBackup"));
        }

        [Fact]
        public void ClassicExplorerShortcut_OpensThisPcInExplorer()
        {
            using (var dir = new TempDir())
            {
                string lnk = dir.File("classic.lnk");
                string explorer = SystemInfo.WindowsExe("explorer.exe");
                SystemInfo.CreateShortcut(lnk, explorer, "", "test", RustyFiles.ThisPc, explorer + ",0");
                Assert.Equal(explorer.ToLowerInvariant() + "|" + RustyFiles.ThisPc, SystemInfo.ShortcutTarget(lnk));
            }
            Assert.EndsWith(@"\Start Menu\Programs\File Explorer (classic).lnk", RustyFiles.ClassicExplorerLink(false));
            Assert.EndsWith(@"\Start Menu\Programs\Explorateur de fichiers (classique).lnk", RustyFiles.ClassicExplorerLink(true));
            Assert.Equal("\"C:\\a b\\rustyfiles.exe\" --background", RustyFiles.RunCommand(@"C:\a b\rustyfiles.exe"));
        }
    }
}
