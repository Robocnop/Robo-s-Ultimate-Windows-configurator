# Brag plan — Robo's Ultimate Windows Configurator (v2.9)

**Format :** vertical 1080×1920, 30 fps, 25 s. **Langues :** anglais (`brag.mp4`) et français (`brag.fr.mp4`), mêmes timings et même bande-son. **Ton :** `default` (punchy, propre, un brin moqueur envers la corvée post-install).

## Réponses
- **C'est quoi ?** Une appli portable, `RoboConfigurator.exe`, qui configure un PC juste après l'installation de Windows 10/11 : logiciels, nettoyage, thème sombre, Edge retiré, barre des tâches rangée, Office, activation.
- **Pour qui ?** Ceux qui réinstallent des PC (le leur, ceux de la famille, des clients) et refont toujours les mêmes clics.
- **Ce qui le distingue :** un seul exe, rien à installer, il suit le thème de Windows et reprend où il s'était arrêté.
- **Nouveautés mises en avant (v2.9) :** le choix du **gestionnaire de fichiers** (l'Explorateur, ou RustyFiles à sa place : dossiers, Win+E et l'épingle de la barre des tâches ; changeable à tout moment, l'Explorateur reste dans le menu Démarrer) et l'étape **File Converter** (convertir un fichier par clic droit).
- **Vrai produit montré :** la fenêtre « Configuration en cours » avec les vraies étapes de `MainWindow.xaml.cs` (dont File Converter et Gestionnaire de fichiers, badges NOUVEAU), la vraie carte « Gestionnaire de fichiers » de la page Options (`MainWindow.xaml`), les vraies icônes de RustyFiles et de File Converter, et le vrai sous-menu de File Converter (préréglages « To Png », « To Mp3 »... de son `Settings.default.xml`).

## Identité visuelle
- Fond Windows 11 avec bloom, qui passe du clair au sombre quand CrapFixer applique « Enable Dark Theme » (la fenêtre de l'appli bascule avec, comme la vraie).
- Bleu Windows `#0078D4` / `#4cc2ff`, dégradé magenta → violet → bleu pour le titre ; orange RustyFiles `#ff6a1a` pour son passage.
- Polices : Segoe UI Variable (titres et appli), Cascadia Mono (lien GitHub).

## Storyboard
| # | Temps | Scène | Texte à l'écran | Son |
|---|---|---|---|---|
| 1 | 0–3,9 s | **Hook.** Bureau clair, les corvées tombent une à une. | « Windows vient de s'installer. », 5 corvées, « …et tu fais tout à la main ? » | Pad qui monte, ticks |
| 2 | 4–7,4 s | **Reveal.** Icône `RoboConfigurator.exe`, double-clic, titre. | « Un double-clic. Il fait le reste. » | Clics, le beat démarre |
| 3 | 7,5–14,3 s | **L'appli.** « Configuration en cours » : Ninite, BatteryHub, File Converter (NOUVEAU), CrapFixer (Réglage 1→47, bascule en sombre), Edge, Gestionnaire de fichiers (NOUVEAU, « Installation de RustyFiles 1.2.1... »), Barre des tâches, Office, Activation. | Pastilles : « File Converter », « thème sombre », « Edge viré », « RustyFiles » | Ticks par étape, swell au passage en sombre |
| 4 | 14,4–18,9 s | **Nouveau · v2.9 — gestionnaire de fichiers.** Carte Options « Gestionnaire de fichiers », la liste s'ouvre, le curseur choisit RustyFiles ; en dessous, l'épingle de l'Explorateur de la barre des tâches devient RustyFiles. | « Ton gestionnaire de fichiers. Tu choisis. » / « Dossiers et Win+E dans RustyFiles. Retour à l'Explorateur quand tu veux. » | Clic, souffle, note montante au changement d'icône |
| 5 | 19,0–21,5 s | **File Converter.** Clic droit sur `vacances.heic` → File Converter ▸ To Png ; le fichier `vacances.png` apparaît. | « Et File Converter : clic droit, c'est converti. » | Clic, deux notes |
| 6 | 21,6–25 s | **Outro.** Pastille « v2.9 · RustyFiles · File Converter », titre, `RoboConfigurator.exe`, lien GitHub. | « Windows 10 & 11 · un seul exe, rien à installer » | Accord final, fade |

Affiche (`brag.jpg`, `brag.fr.jpg`, image 0 des vidéos) : 18,3 s, la carte Options sur RustyFiles avec la barre des tâches qui l'épingle.

## Régénérer
Dans `brag-output/work` : `VIDEO_LANG=en node capture.mjs frames` (ou `fr`), `python synth.py`, puis ffmpeg (images + `audio.wav` → `brag.mp4` / `brag.fr.mp4`). Les textes des deux langues sont dans l'objet `S` de `video.html`.
`README.md` affiche `brag.mp4` et `README.fr.md` affiche `brag.fr.mp4`, envoyés sur GitHub (adresses user-attachments) : après une nouvelle version, glisser les nouveaux mp4 dans un commentaire de ticket (sans l'envoyer) et remplacer les adresses.
