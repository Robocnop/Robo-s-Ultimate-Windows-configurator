using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RoboConfigurator.Core;
using Xunit;

namespace RoboConfigurator.Tests
{
    public class TaskbarPinsTests : IDisposable
    {
        public void Dispose() => Lang.Set("en");

        private static readonly XNamespace Taskbar = "http://schemas.microsoft.com/Start/2014/TaskbarLayout";

        private static XElement[] PinElements(string layout) =>
            XDocument.Parse(layout).Descendants(Taskbar + "TaskbarPinList").Single().Elements().ToArray();

        [Fact]
        public void Default_PutsCommandPromptRightBeforePowerShell()
        {
            int cmd = Array.IndexOf(TaskbarPins.Default, "cmd"), ps = Array.IndexOf(TaskbarPins.Default, "powershell");
            Assert.True(cmd >= 0 && ps == cmd + 1);
            // Plus de Terminal par défaut : c'est l'invite de commandes qui est à côté de PowerShell
            Assert.DoesNotContain("terminal", TaskbarPins.Default);
        }

        [Fact]
        public void Default_LayoutIsValidXmlInTheOrderGiven()
        {
            var pins = PinElements(TaskbarPins.Layout(TaskbarPins.Default));
            Assert.Equal(TaskbarPins.Default.Length, pins.Length);
            Assert.Equal("Microsoft.Windows.Explorer", (string)pins[0].Attribute("DesktopApplicationID"));
            Assert.EndsWith(@"\System Tools\Command Prompt.lnk", (string)pins[2].Attribute("DesktopApplicationLinkPath"));
            Assert.EndsWith(@"\Windows PowerShell\Windows PowerShell.lnk", (string)pins[3].Attribute("DesktopApplicationLinkPath"));
            Assert.Equal("UWA", pins[4].Name.LocalName);
        }

        [Fact]
        public void Layout_FollowsTheChosenOrder()
        {
            var pins = PinElements(TaskbarPins.Layout(new[] { "powershell", "explorer" }));
            Assert.Equal(2, pins.Length);
            Assert.EndsWith("Windows PowerShell.lnk", (string)pins[0].Attribute("DesktopApplicationLinkPath"));
            Assert.Equal("Microsoft.Windows.Explorer", (string)pins[1].Attribute("DesktopApplicationID"));
        }

        [Fact]
        public void Normalize_KeepsOrder_DropsUnknownAndDuplicates()
        {
            Assert.Equal(new[] { "powershell", "cmd" }, TaskbarPins.Normalize(new[] { " PowerShell", "nope", "CMD", "powershell" }));
            Assert.Empty(TaskbarPins.Normalize(null));
        }

        [Fact]
        public void Catalog_IdsAreUniqueAndEachPinHasOneKind()
        {
            Assert.Equal(TaskbarPins.All.Length, TaskbarPins.All.Select(p => p.Id).Distinct().Count());
            Assert.All(TaskbarPins.All, p => Assert.Equal(1, new[] { p.LinkPath, p.AppUserModelId, p.DesktopAppId }.Count(v => v != null)));
            Assert.All(TaskbarPins.Default, id => Assert.NotNull(TaskbarPins.Find(id)));
        }

        [Fact]
        public void Names_AreTranslated()
        {
            Lang.Set("fr");
            Assert.Equal("Invite de commandes, Windows PowerShell", TaskbarPins.Names(new[] { "cmd", "powershell" }));
            Lang.Set("en");
            Assert.Equal("Command Prompt, Windows PowerShell", TaskbarPins.Names(new[] { "cmd", "powershell" }));
        }

        [Fact]
        public void CommandPromptShortcut_StartsCmdExe()
        {
            // Lecture seule du raccourci livré avec Windows : c'est bien cmd.exe qui sera épinglé à côté de PowerShell
            string lnk = TaskbarPins.Find("cmd").ExpandedLinkPath;
            if (!File.Exists(lnk)) return;
            Assert.StartsWith(SystemInfo.SystemExe("cmd.exe").ToLowerInvariant() + "|", SystemInfo.ShortcutTarget(lnk));
        }

        [Fact]
        public void PowerShellShortcut_IsFoundWhereverThisWindowsPutsIt()
        {
            // Ancien profil : dans AppData ; Windows 11 récent : « Windows PowerShell 5.1.lnk » dans ProgramData
            var candidates = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\Windows PowerShell\Windows PowerShell.lnk"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Microsoft\Windows\Start Menu\Programs\Windows PowerShell\Windows PowerShell 5.1.lnk"),
            };
            if (!candidates.Any(File.Exists)) return;
            Assert.True(File.Exists(TaskbarPins.Find("powershell").ExpandedLinkPath));
            Assert.Empty(TaskbarPins.MissingShortcuts(new[] { "powershell" }));
        }

        [Fact]
        public void CreatedShortcut_PointsToItsTarget()
        {
            using (var dir = new TempDir())
            {
                string lnk = Path.Combine(dir.File("Windows PowerShell"), "Windows PowerShell.lnk");
                string exe = SystemInfo.SystemExe(@"WindowsPowerShell\v1.0\powershell.exe");
                SystemInfo.CreateShortcut(lnk, exe, "%HOMEDRIVE%%HOMEPATH%", "Windows PowerShell");
                Assert.Equal(exe.ToLowerInvariant() + "|", SystemInfo.ShortcutTarget(lnk));
            }
        }

        [Fact]
        public void Options_Pins()
        {
            var o = Options.Parse(new[] { "-Pins", "cmd, PowerShell,explorer" });
            Assert.Empty(o.Errors);
            Assert.Equal(new[] { "cmd", "powershell", "explorer" }, o.Pins);

            o = Options.Parse(new[] { "-Pins", "cmd,inconnu" });
            Assert.Single(o.Errors);
            Assert.Equal(new[] { "cmd" }, o.Pins);

            o = Options.Parse(new[] { "-Pins", "inconnu" });
            Assert.Equal(2, o.Errors.Count);
            Assert.Equal(TaskbarPins.Default, o.Pins);
        }

        [Fact]
        public void RunConfig_PinsRoundTrip_AndOldConfigsGetTheDefault()
        {
            using (var dir = new TempDir())
            {
                new RunConfig { TaskbarPins = new[] { "terminal", "cmd" } }.Save(dir.File("c.json"));
                Assert.Equal(new[] { "terminal", "cmd" }, RunConfig.Load(dir.File("c.json")).TaskbarPins);

                // Configuration d'avant la v2.8.0 (pas de TaskbarPins), ou liste sans épingle connue
                File.WriteAllText(dir.File("old.json"), "{\"Steps\":[\"Taskbar\"]}");
                Assert.Equal(TaskbarPins.Default, RunConfig.Load(dir.File("old.json")).TaskbarPins);
                File.WriteAllText(dir.File("unknown.json"), "{\"Steps\":[\"Taskbar\"],\"TaskbarPins\":[\"x\"]}");
                Assert.Equal(TaskbarPins.Default, RunConfig.Load(dir.File("unknown.json")).TaskbarPins);
            }
        }

        [Fact]
        public void BatteryHub_IsAStepWithAVerifiedDownload()
        {
            Assert.Equal(1, Array.IndexOf(StepNames.All, StepNames.BatteryHub));
            var payload = Payloads.ForStep(StepNames.BatteryHub, new RunConfig());
            Assert.Same(Payloads.BatteryHub, payload);
            Assert.StartsWith("https://github.com/imacnop/Wireless-Device-Battery-Monitor/releases/download/", payload.Url);
            Assert.Equal(64, payload.Sha256.Length);
            Assert.Equal("BatteryHub (wireless batteries)", StepNames.Display(StepNames.BatteryHub));
        }
    }
}
