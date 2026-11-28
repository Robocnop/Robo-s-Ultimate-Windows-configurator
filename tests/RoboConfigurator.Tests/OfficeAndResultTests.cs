using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using RoboConfigurator.Core;
using Xunit;

namespace RoboConfigurator.Tests
{
    public class OfficeAndResultTests : IDisposable
    {
        public void Dispose() => Lang.Set("en");

        [Theory]
        [InlineData("fr-FR", "fr-fr")]
        [InlineData("fr-BE", "fr-fr")]
        [InlineData("fr-CA", "fr-ca")]
        [InlineData("en-AU", "en-us")]
        [InlineData("pt-BR", "pt-br")]
        [InlineData("nb-NO", "nb-no")]
        [InlineData("zh-TW", "zh-tw")]
        [InlineData("sw-KE", "en-us")]
        public void Language_FollowsWindowsWithFallback(string windows, string office) =>
            Assert.Equal(office, OfficeChoice.ResolveLanguage("", new CultureInfo(windows)));

        [Fact]
        public void Language_ChosenOneWins_UnknownIsRejected()
        {
            Assert.Equal("de-de", OfficeChoice.ResolveLanguage("DE-DE", new CultureInfo("fr-FR")));
            Assert.Null(OfficeChoice.NormalizeLanguage("klingon"));
            Assert.Equal("", OfficeChoice.NormalizeLanguage("auto"));
        }

        [Fact]
        public void Platform_Arm64UsesTheX64Installer()
        {
            Assert.Equal("x64", OfficeChoice.Platform(Architecture.X64, true));
            Assert.Equal("x64", OfficeChoice.Platform(Architecture.Arm64, true));
            Assert.Equal("x86", OfficeChoice.Platform(Architecture.X86, false));
        }

        [Fact]
        public void OfficePayload_IsTheOfficialMicrosoftInstaller()
        {
            if (Payloads.IsEmbedded(Payloads.Office)) return;
            var payload = Payloads.ForStep(StepNames.Office, new RunConfig { OfficeProduct = "ProPlus2024Retail", OfficeLanguage = "fr-fr" });
            Assert.StartsWith("https://c2rsetup.officeapps.live.com/c2r/download.aspx?ProductreleaseID=ProPlus2024Retail&platform=", payload.Url);
            Assert.Contains("&language=fr-fr&version=O16GA", payload.Url);
            Assert.Equal(Payloads.MicrosoftSigner, payload.Signer);
            Assert.DoesNotContain("nextcloud", payload.Url);
            Assert.Equal(OfficeChoice.DefaultProduct, OfficeChoice.NormalizeProduct("nope"));
        }

        [Fact]
        public void TaskbarLook_RegistryValues()
        {
            var config = new RunConfig { TaskbarAlignment = "left", TaskbarSearch = "icon", TaskbarTaskView = "hide", TaskbarWidgets = "hide" };
            var win11 = TaskbarLook.Changes(config, true).ToDictionary(c => c.Name);
            Assert.Equal(0, win11["TaskbarAl"].Value);
            Assert.Equal(1, win11["SearchboxTaskbarMode"].Value);
            Assert.Equal(0, win11["ShowTaskViewButton"].Value);
            Assert.True(win11["AllowNewsAndInterests"].Machine);
            Assert.Equal(0, win11["AllowNewsAndInterests"].Value);

            var win10 = TaskbarLook.Changes(config, false).Select(c => c.Name).ToList();
            Assert.DoesNotContain("TaskbarAl", win10);
            Assert.Contains("EnableFeeds", win10);

            Assert.Empty(TaskbarLook.Changes(new RunConfig(), true));
            Assert.Null(TaskbarLook.Changes(new RunConfig { TaskbarWidgets = "show" }, true).Single().Value);
        }

        [Fact]
        public void CustomPin_AcceptsOnlyAbsoluteLnkPaths()
        {
            var pin = TaskbarPins.Find(@"lnk:C:\ProgramData\Microsoft\Windows\Start Menu\Programs\VLC media player.lnk");
            Assert.NotNull(pin);
            Assert.Equal("VLC media player", pin.Name);
            Assert.Contains("DesktopApplicationLinkPath", pin.XmlElement);
            Assert.Null(TaskbarPins.Find(@"lnk:C:\Windows\notepad.exe"));
            Assert.Null(TaskbarPins.Find("lnk:relative.lnk"));
            Assert.Null(TaskbarPins.Find(@"lnk:C:x.lnk"));
            Assert.Null(TaskbarPins.Find(@"lnk:\x.lnk"));
            Assert.NotNull(TaskbarPins.Find(@"lnk:\\serveur\partage\x.lnk"));
            Assert.Equal(new[] { "cmd", @"lnk:C:\a b\x.lnk" }, TaskbarPins.Normalize(new[] { "cmd", @"lnk:C:\a b\x.lnk", @"lnk:C:\bad.exe" }));
        }

        [Fact]
        public void WindowsSandbox_IsRecognisedByItsAccount()
        {
            Assert.True(SystemInfo.IsWindowsSandbox("WDAGUtilityAccount"));
            Assert.True(SystemInfo.IsWindowsSandbox("wdagutilityaccount"));
            Assert.False(SystemInfo.IsWindowsSandbox("roboc"));
            Assert.False(SystemInfo.IsWindowsSandbox(null));
        }

        [Fact]
        public void WindowsSandbox_SkipsOnlyTheStepsThatCannotRunThere()
        {
            var skipped = StepNames.All.Where(s => SystemInfo.SandboxSkipReason(s) != null).ToArray();
            Assert.Equal(new[] { StepNames.Edge, StepNames.Activation }.OrderBy(s => s), skipped.OrderBy(s => s));
            Lang.Set("fr");
            Assert.StartsWith("Passée dans Windows Sandbox", SystemInfo.SandboxSkipReason(StepNames.Edge));
        }

        [Fact]
        public void Config_NewFieldsRoundTrip_OldConfigsGetDefaults()
        {
            using (var dir = new TempDir())
            {
                new RunConfig { OpenResultPage = false, OfficeProduct = "ProPlus2021Retail", OfficeLanguage = "it-it", TaskbarAlignment = "left" }.Save(dir.File("c.json"));
                var loaded = RunConfig.Load(dir.File("c.json"));
                Assert.False(loaded.OpenResultPage);
                Assert.Equal("ProPlus2021Retail", loaded.OfficeProduct);
                Assert.Equal("it-it", loaded.OfficeLanguage);
                Assert.Equal("left", loaded.TaskbarAlignment);

                File.WriteAllText(dir.File("old.json"), "{\"Steps\":[\"Office\"],\"TaskbarAlignment\":\"diagonal\"}");
                var old = RunConfig.Load(dir.File("old.json"));
                Assert.True(old.OpenResultPage);
                Assert.Equal(OfficeChoice.DefaultProduct, old.OfficeProduct);
                Assert.Equal("", old.OfficeLanguage);
                Assert.Equal("", old.TaskbarAlignment);
            }
        }

        [Fact]
        public void ResultPage_IsEscapedHtmlWithVerdictAndThanks()
        {
            Lang.Set("fr");
            var outcomes = new[]
            {
                new StepOutcome("Ninite", OutcomeKind.Ok, "OK", "Terminée"),
                new StepOutcome("Office", OutcomeKind.Failed, "EN ÉCHEC", "<script>alert(1)</script>"),
            };
            string html = ResultPage.Build("PC-<1>", outcomes, new[] { "RAPPORT & co" }, new DateTime(2026, 11, 28, 14, 5, 0));
            Assert.StartsWith("<!doctype html>", html);
            Assert.DoesNotContain("<script>", html);
            Assert.Contains("&lt;script&gt;", html);
            Assert.Contains("PC-&lt;1&gt;", html);
            Assert.Contains("RAPPORT &amp; co", html);
            Assert.Contains("1 étape(s) en échec", html);
            Assert.Contains("Merci", html);
            Assert.Contains(ResultPage.RepoUrl, html);
            Assert.DoesNotContain("http://", html);
        }
    }
}
