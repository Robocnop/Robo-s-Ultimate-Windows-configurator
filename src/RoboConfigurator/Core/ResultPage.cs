using System;
using System.Collections.Generic;
using System.Linq;

using System.Text;

namespace RoboConfigurator.Core
{
    public enum OutcomeKind { Ok, Warning, Failed, Skipped }

    public sealed class StepOutcome
    {
        public StepOutcome(string title, OutcomeKind kind, string state, string detail)
        {
            Title = title; Kind = kind; State = state; Detail = detail ?? "";
        }
        public string Title { get; }
        public OutcomeKind Kind { get; }
        public string State { get; }
        public string Detail { get; }
    }

    /// <summary>Page HTML autonome (aucune ressource externe) ouverte à la fin, ou à la prochaine ouverture de session.</summary>
    public static class ResultPage
    {
        public const string RepoUrl = "https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator";

        // WebUtility.HtmlEncode de .NET Framework transforme aussi les accents en entités numériques
        private static string E(string text) =>
            (text ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&#39;");

        public static string Build(string pcName, IList<StepOutcome> outcomes, IEnumerable<string> reportLines, DateTime when)
        {
            int failed = outcomes.Count(o => o.Kind == OutcomeKind.Failed);
            int warnings = outcomes.Count(o => o.Kind == OutcomeKind.Warning);
            int done = outcomes.Count(o => o.Kind == OutcomeKind.Ok);
            string verdictClass = failed > 0 ? "fail" : warnings > 0 ? "warn" : "ok";
            string verdict = failed > 0 ? Lang.T($"{failed} step(s) failed", $"{failed} étape(s) en échec")
                           : warnings > 0 ? Lang.T($"Done, {warnings} point(s) to check", $"Terminé, {warnings} point(s) à vérifier")
                           : Lang.T("Everything went well", "Tout s'est bien passé");
            string advice = failed > 0 ? Lang.T("Run the app again to retry the failed steps: completed steps are not redone.",
                                                "Relancez l'application pour réessayer les étapes en échec : les étapes réussies ne sont pas refaites.")
                          : warnings > 0 ? Lang.T("The PC is set up. Have a quick look at the points below.", "Le PC est configuré. Jetez un œil aux points ci-dessous.")
                          : Lang.T("The PC is ready to use.", "Le PC est prêt à l'emploi.");

            var html = new StringBuilder();
            html.Append("<!doctype html><html lang=\"").Append(Lang.T("en", "fr")).Append("\"><head><meta charset=\"utf-8\">")
                .Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">")
                .Append("<title>").Append(E(Lang.T($"Setup result - {pcName}", $"Résultat de la configuration - {pcName}"))).Append("</title>")
                .Append("<style>").Append(Css).Append("</style></head><body><main>");

            html.Append("<header><p class=\"app\">Robo's Ultimate Windows Configurator</p>")
                .Append("<h1>").Append(E(pcName)).Append("</h1>")
                .Append("<p class=\"muted\">").Append(E(Lang.T($"Set up on {Lang.Date(when)} at {when:HH:mm}", $"Configuré le {Lang.Date(when)} à {when:HH:mm}"))).Append("</p></header>");

            html.Append("<section class=\"verdict ").Append(verdictClass).Append("\"><h2>").Append(E(verdict)).Append("</h2><p>").Append(E(advice)).Append("</p>")
                .Append("<p class=\"counts\">").Append(E(Lang.T($"{done} done · {warnings} to check · {failed} failed", $"{done} faite(s) · {warnings} à vérifier · {failed} en échec"))).Append("</p></section>");

            html.Append("<section><h2>").Append(E(Lang.T("Steps", "Étapes"))).Append("</h2><ul class=\"steps\">");
            foreach (var o in outcomes)
            {
                string cls = o.Kind.ToString().ToLowerInvariant();
                html.Append("<li class=\"").Append(cls).Append("\"><span class=\"dot\"></span><div><strong>").Append(E(o.Title)).Append("</strong>");
                if (o.Detail.Length > 0) html.Append("<span class=\"detail\">").Append(E(o.Detail)).Append("</span>");
                html.Append("</div><span class=\"pill\">").Append(E(o.State)).Append("</span></li>");
            }
            html.Append("</ul></section>");

            html.Append("<section><details><summary>").Append(E(Lang.T("Full PC report", "Rapport complet du poste"))).Append("</summary><pre>")
                .Append(E(string.Join("\n", reportLines))).Append("</pre></details></section>");

            html.Append("<section class=\"thanks\"><h2>").Append(E(Lang.T("Thank you!", "Merci !"))).Append("</h2><p>")
                .Append(E(Lang.T("Thanks for using Robo's Ultimate Windows Configurator. If it saved you time, a star on GitHub is always appreciated, and so are bug reports and ideas.",
                                 "Merci d'avoir utilisé Robo's Ultimate Windows Configurator. S'il vous a fait gagner du temps, une étoile sur GitHub fait toujours plaisir, tout comme les signalements de bugs et les idées.")))
                .Append("</p><p class=\"sign\">Robocnop</p><p><a href=\"").Append(RepoUrl).Append("\">").Append(E(Lang.T("Project page on GitHub", "Page du projet sur GitHub"))).Append("</a></p></section>");

            html.Append("</main></body></html>");
            return html.ToString();
        }

        private const string Css =
            ":root{color-scheme:light dark;--bg:#f3f3f3;--card:#fff;--text:#1b1b1b;--muted:#5d5d5d;--line:#e3e3e3;--ok:#0f7b0f;--warn:#9d5d00;--fail:#c42b1c;--skip:#8a8a8a;--accent:#005fb8}" +
            "@media (prefers-color-scheme:dark){:root{--bg:#202020;--card:#2b2b2b;--text:#f3f3f3;--muted:#b5b5b5;--line:#3a3a3a;--ok:#6ccb5f;--warn:#fce100;--fail:#ff99a4;--skip:#9a9a9a;--accent:#60cdff}}" +
            "*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--text);font:15px/1.5 'Segoe UI Variable','Segoe UI',system-ui,sans-serif}" +
            "main{max-width:860px;margin:0 auto;padding:32px 16px 48px}header{margin-bottom:20px}.app{margin:0;color:var(--accent);font-weight:600}" +
            "h1{margin:4px 0;font-size:30px}h2{margin:0 0 10px;font-size:18px}.muted{margin:0;color:var(--muted)}" +
            "section{background:var(--card);border:1px solid var(--line);border-radius:8px;padding:18px 20px;margin-top:14px}" +
            ".verdict{border-left:6px solid var(--ok)}.verdict.warn{border-left-color:var(--warn)}.verdict.fail{border-left-color:var(--fail)}.verdict p{margin:4px 0}.counts{color:var(--muted)}" +
            ".steps{list-style:none;margin:0;padding:0}.steps li{display:flex;gap:12px;align-items:flex-start;padding:10px 0;border-top:1px solid var(--line)}.steps li:first-child{border-top:0}" +
            ".steps div{flex:1;min-width:0}.detail{display:block;color:var(--muted);font-size:13px;overflow-wrap:anywhere}" +
            ".dot{width:10px;height:10px;border-radius:50%;margin-top:7px;flex:none;background:var(--skip)}.ok .dot{background:var(--ok)}.warning .dot{background:var(--warn)}.failed .dot{background:var(--fail)}" +
            ".pill{flex:none;font-size:12px;padding:2px 10px;border-radius:999px;border:1px solid var(--line);color:var(--muted)}.ok .pill{color:var(--ok)}.warning .pill{color:var(--warn)}.failed .pill{color:var(--fail)}" +
            "summary{cursor:pointer;font-weight:600}pre{white-space:pre-wrap;overflow-wrap:anywhere;font:12px/1.45 'Cascadia Mono',Consolas,monospace;margin:12px 0 0}" +
            ".thanks .sign{font-style:italic;color:var(--muted)}a{color:var(--accent)}";
    }
}
