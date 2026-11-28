using System;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;

namespace RoboConfigurator.Core
{
    public sealed class OfficeProduct
    {
        private readonly string[] _name;
        public OfficeProduct(string id, string en, string fr) { Id = id; _name = new[] { en, fr }; }
        public string Id { get; }
        public string Name => Lang.T(_name[0], _name[1]);
    }

    /// <summary>
    /// Installateurs Click-to-Run officiels de Microsoft (liens recensés par massgrave.dev/office_c2r_links),
    /// choisis selon la langue et l'architecture du PC.
    /// </summary>
    public static class OfficeChoice
    {
        public const string DefaultProduct = "O365ProPlusRetail";
        public const string AutoLanguage = "";

        public static readonly OfficeProduct[] Products =
        {
            new OfficeProduct("O365ProPlusRetail", "Microsoft 365 Apps (recommended)", "Microsoft 365 Apps (recommandé)"),
            new OfficeProduct("ProPlus2024Retail", "Office 2024 Professional Plus", "Office 2024 Professionnel Plus"),
            new OfficeProduct("ProPlus2021Retail", "Office 2021 Professional Plus", "Office 2021 Professionnel Plus"),
            new OfficeProduct("HomeBusiness2024Retail", "Office 2024 Home & Business", "Office 2024 Famille et Petite Entreprise"),
        };

        // Langues d'interface d'Office ; la première d'un préfixe sert de repli (fr-BE -> fr-fr)
        public static readonly string[] Languages =
        {
            "en-us", "en-gb", "fr-fr", "fr-ca", "de-de", "es-es", "es-mx", "it-it", "nl-nl", "pt-pt", "pt-br",
            "ar-sa", "bg-bg", "cs-cz", "da-dk", "el-gr", "et-ee", "fi-fi", "he-il", "hi-in", "hr-hr", "hu-hu",
            "id-id", "ja-jp", "kk-kz", "ko-kr", "lt-lt", "lv-lv", "ms-my", "nb-no", "pl-pl", "ro-ro", "ru-ru",
            "sk-sk", "sl-si", "sr-latn-rs", "sv-se", "th-th", "tr-tr", "uk-ua", "vi-vn", "zh-cn", "zh-tw",
        };

        public static OfficeProduct FindProduct(string id) =>
            Products.FirstOrDefault(p => p.Id.Equals((id ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

        public static string NormalizeProduct(string id) => FindProduct(id)?.Id ?? DefaultProduct;

        /// <summary>Langue Office demandée, "" = celle de Windows ; null si inconnue.</summary>
        public static string NormalizeLanguage(string value)
        {
            value = (value ?? "").Trim().ToLowerInvariant();
            if (value.Length == 0 || value == "auto") return AutoLanguage;
            return Languages.Contains(value) ? value : null;
        }

        public static string ResolveLanguage(string configured, CultureInfo windows)
        {
            if (!string.IsNullOrEmpty(NormalizeLanguage(configured))) return NormalizeLanguage(configured);
            string name = (windows?.Name ?? "").ToLowerInvariant();
            if (Languages.Contains(name)) return name;
            // zh-Hant-TW, sr-Latn-RS... : comparés sans le script
            string prefix = name.Split('-')[0];
            if (name.StartsWith("zh-hant") || name == "zh-hk" || name == "zh-mo") return "zh-tw";
            if (prefix == "nn" || prefix == "no") return "nb-no";
            return Languages.FirstOrDefault(l => l.Split('-')[0] == prefix) ?? "en-us";
        }

        /// <summary>Microsoft ne publie pas de lien arm64 : l'installateur x64 installe la version ARM64 sur Windows 11 ARM.</summary>
        public static string Platform(Architecture os, bool is64Bit) =>
            os == Architecture.Arm64 || os == Architecture.X64 || is64Bit ? "x64" : "x86";

        public static string Platform() => Platform(RuntimeInformation.OSArchitecture, Environment.Is64BitOperatingSystem);

        public static string Url(string product, string language, string platform) =>
            $"https://c2rsetup.officeapps.live.com/c2r/download.aspx?ProductreleaseID={NormalizeProduct(product)}&platform={platform}&language={language}&version=O16GA";

        public static string FileName(string product, string language, string platform) =>
            $"OfficeSetup-{NormalizeProduct(product)}-{language}-{platform}.exe";
    }
}
