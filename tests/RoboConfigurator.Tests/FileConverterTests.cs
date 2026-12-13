using System;
using System.IO;
using RoboConfigurator.Core;
using Xunit;

namespace RoboConfigurator.Tests
{
    public class FileConverterTests
    {
        private static readonly byte[] OleHeader = { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1, 0, 0 };

        [Fact]
        public void Step_ComesRightAfterBatteryHub_AndIsOnByDefault()
        {
            Assert.Equal(Array.IndexOf(StepNames.All, StepNames.BatteryHub) + 1, Array.IndexOf(StepNames.All, StepNames.FileConverter));
            Assert.Contains(StepNames.FileConverter, new RunConfig().Steps);
            Assert.Equal("File Converter", StepNames.Display(StepNames.FileConverter));
            Assert.Null(SystemInfo.SandboxSkipReason(StepNames.FileConverter));
            var o = Options.Parse(new[] { "-Skip", "FileConverter" });
            Assert.Empty(o.Errors);
            Assert.Equal(new[] { StepNames.FileConverter }, o.Skip);
        }

        [Fact]
        public void Payload_IsTheSignedMsiOfThePinnedRelease()
        {
            var payload = Payloads.ForStep(StepNames.FileConverter, new RunConfig());
            Assert.Same(Payloads.FileConverter, payload);
            Assert.Equal($"https://github.com/Tichau/FileConverter/releases/download/v{Payloads.FileConverterVersion}/FileConverter-{Payloads.FileConverterVersion}-x64-setup.msi", payload.Url);
            Assert.EndsWith(".msi", payload.File);
            Assert.Equal(Payloads.FileConverterSigner, payload.Signer);
            Assert.Equal(64, payload.Sha256.Length);
        }

        [Fact]
        public void Msi_FormatIsChecked()
        {
            using (var dir = new TempDir())
            {
                File.WriteAllBytes(dir.File("ok.msi"), OleHeader);
                Assert.NotNull(Payloads.Verify(new Payload("ok.msi", ""), dir.File("ok.msi")));

                File.WriteAllText(dir.File("page.msi"), "<!DOCTYPE html><html>Not found</html>");
                Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("page.msi", ""), dir.File("page.msi")));

                File.WriteAllBytes(dir.File("exe.msi"), new byte[] { 0x4D, 0x5A, 0x90, 0 });
                Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("exe.msi", ""), dir.File("exe.msi")));

                // Format correct mais pas signé : refusé quand un signataire est attendu
                Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("ok.msi", "", Payloads.FileConverterSigner), dir.File("ok.msi")));
            }
        }
    }
}
