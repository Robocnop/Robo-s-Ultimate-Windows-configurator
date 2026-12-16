using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
using RoboConfigurator.Core;
using Xunit;

namespace RoboConfigurator.Tests
{
    public class PayloadsTests : IDisposable
    {
        private readonly TempDir _dir = new TempDir();
        public void Dispose() => _dir.Dispose();

        private string Write(string name, byte[] content) { string p = _dir.File(name); File.WriteAllBytes(p, content); return p; }
        private string Write(string name, string content) => Write(name, Encoding.UTF8.GetBytes(content));

        // Exe signé (Authenticode intégré) présent sur tout PC avec le SDK .NET, y compris la CI
        private static readonly string SignedExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"dotnet\dotnet.exe");

        [Fact]
        public void Zip_Ok() => Assert.NotNull(Payloads.Verify(new Payload("a.zip", ""), Write("a.zip", new byte[] { 0x50, 0x4B, 3, 4, 0, 0 })));

        [Fact]
        public void Zip_HtmlPageIsRejectedWithAClearMessage()
        {
            Lang.Set("en");
            var ex = Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("a.zip", ""), Write("a.zip", "\r\n  <!DOCTYPE html><html>Not found</html>")));
            Assert.Contains("web page", ex.Message);
        }

        [Fact]
        public void EmptyFileIsRejected() => Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("a.zip", ""), Write("a.zip", new byte[0])));

        [Fact]
        public void Cmd_Ok() => Payloads.Verify(new Payload("MAS_AIO.cmd", ""), Write("MAS_AIO.cmd", "@::Please don't edit\r\n@echo off"));

        [Fact]
        public void Cmd_BinaryIsRejected() => Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("x.cmd", ""), Write("x.cmd", new byte[] { 0x40, 0, 1, 2 })));

        [Fact]
        public void Exe_NotMzIsRejected() => Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("x.exe", ""), Write("x.exe", "hello")));

        [Fact]
        public void Exe_UnsignedIsRejectedWhenASignerIsExpected() =>
            Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("x.exe", "", Payloads.MicrosoftSigner), Write("x.exe", new byte[] { 0x4D, 0x5A, 0x90, 0 })));

        [Fact]
        public void Exe_WithoutExpectedSigner_OnlyFormatIsChecked() => Payloads.Verify(new Payload("x.exe", ""), Write("x.exe", new byte[] { 0x4D, 0x5A, 0x90, 0 }));

        [Fact]
        public void Exe_SignedByTheExpectedSigner()
        {
            if (!File.Exists(SignedExe)) return;
            Assert.Contains(".NET", Payloads.Verify(new Payload("dotnet.exe", "", ".NET"), SignedExe));
        }

        [Fact]
        public void Exe_SignedBySomeoneElseIsRejected()
        {
            if (!File.Exists(SignedExe)) return;
            Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("dotnet.exe", "", Payloads.NiniteSigner), SignedExe));
        }

        [Fact]
        public void CrapFixer_IsThePinnedOfficialRelease()
        {
            var payload = Payloads.ForStep(StepNames.CrapFixer, new RunConfig());
            Assert.Same(Payloads.CrapFixer, payload);
            Assert.Equal($"https://github.com/builtbybel/CrapFixer/releases/download/{Payloads.CrapFixerVersion}/CrapFixer-net48.zip", payload.Url);
            Assert.Equal(64, payload.Sha256.Length);
        }

        [Fact]
        public void Sha256_Checked()
        {
            string path = Write("a.cmd", "@echo off");
            const string wrong = "5A6D3F8D4E3A1F0A8C1B9F6E2D4C7B8A9E0F1D2C3B4A5968778695A4B3C2D1E0";
            Assert.Throws<InvalidPayloadException>(() => Payloads.Verify(new Payload("a.cmd", "", null, wrong), path));
            string real;
            using (var sha = System.Security.Cryptography.SHA256.Create()) real = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "");
            Assert.Contains("SHA-256 OK", Payloads.Verify(new Payload("a.cmd", "", null, real.ToLowerInvariant()), path));
        }

        [Fact]
        public void Ensure_ReplacesAnInvalidFileAlreadyPresent()
        {
            // Fichier remplacé par une page web : il est supprimé puis retéléchargé (ici, échec réseau voulu)
            Write("CrapFixer.zip", "<html>");
            var payload = new Payload("CrapFixer.zip", "http://127.0.0.1:9/none.zip");
            var delays = Payloads.RetryDelaysSeconds;
            Payloads.RetryDelaysSeconds = new[] { 0, 0 };
            try { Assert.ThrowsAny<Exception>(() => Payloads.Ensure(payload, _dir.Path)); }
            finally { Payloads.RetryDelaysSeconds = delays; }
            Assert.False(File.Exists(_dir.File("CrapFixer.zip")));
            Assert.False(File.Exists(_dir.File("CrapFixer.zip.part")));
        }

        [Fact]
        public void CheckLink_UnreachableServer_ClearError()
        {
            Lang.Set("en");
            var ex = Assert.ThrowsAny<Exception>(() => Payloads.CheckLink(new Payload("CrapFixer.zip", "http://127.0.0.1:9/none.zip")));
            Assert.Contains("CrapFixer.zip", ex.Message);
            Assert.Contains("127.0.0.1", ex.Message);
        }

        [Theory]
        [InlineData(404, "404")]
        [InlineData(403, "403")]
        [InlineData(503, "503")]
        public void Describe_HttpErrors(int status, string expected) =>
            Assert.Contains(expected, Payloads.Describe(new DownloadHttpException(status, "x")));

        [Fact]
        public void Describe_NoInternet()
        {
            Lang.Set("en");
            var ex = new Exception("outer", new WebException("raw", WebExceptionStatus.NameResolutionFailure));
            Assert.Contains("no Internet connection", Payloads.Describe(ex));
        }

        private string WriteZip(string name, string entryName, string content)
        {
            string path = _dir.File(name);
            using (var stream = File.Create(path))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
            {
                var entry = archive.CreateEntry(entryName);
                using (var writer = new StreamWriter(entry.Open(), Encoding.ASCII))
                    writer.Write(content);
            }
            return path;
        }

        [Fact]
        public void MasPayload_UsesAzureDevOpsZip()
        {
            Assert.Equal("MAS.zip", Payloads.Mas.File);
            Assert.Equal("https://dev.azure.com/massgrave/Microsoft-Activation-Scripts/_apis/git/repositories/Microsoft-Activation-Scripts/items?$format=zip", Payloads.Mas.Url);
            Assert.DoesNotContain("nextcloud", Payloads.Mas.Url);
        }

        [Fact]
        public void ExtractMasScript_ExtractsFromArchiveAndReusesValidFile()
        {
            string zip = WriteZip("MAS.zip", "MAS/All-In-One-Version-KL/MAS_AIO.cmd", "@echo off\r\necho MAS");
            string script = Payloads.ExtractMasScript(zip, _dir.Path);

            Assert.Equal(_dir.File("MAS_AIO.cmd"), script);
            Assert.Equal("@echo off\r\necho MAS", File.ReadAllText(script));
            Assert.False(File.Exists(script + ".part"));

            // Un fichier déjà extrait et valide est réutilisé tel quel
            File.WriteAllText(script, "@echo off\r\necho cached");
            Assert.Equal(script, Payloads.ExtractMasScript(zip, _dir.Path));
            Assert.Equal("@echo off\r\necho cached", File.ReadAllText(script));
        }

        [Fact]
        public void ExtractMasScript_RejectsMissingOrInvalidEntry()
        {
            string missingZip = WriteZip("missing.zip", "README.md", "hi");
            Assert.Throws<InvalidPayloadException>(() => Payloads.ExtractMasScript(missingZip, _dir.Path));

            string htmlZip = WriteZip("html.zip", "MAS/All-In-One-Version-KL/MAS_AIO.cmd", "<html>error</html>");
            Assert.Throws<InvalidPayloadException>(() => Payloads.ExtractMasScript(htmlZip, _dir.Path));
            Assert.False(File.Exists(_dir.File("MAS_AIO.cmd")));
            Assert.False(File.Exists(_dir.File("MAS_AIO.cmd.part")));
        }
    }
}
