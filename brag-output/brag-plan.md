# Brag plan — Robo's Ultimate Windows Configurator (v2.8)

**Format :** vertical 1080×1920, 30 fps, 24,3 s. **Langues :** anglais (`brag.mp4`) et français (`brag.fr.mp4`), mêmes timings et même bande-son. **Ton :** `default` (punchy, propre, un brin moqueur envers la corvée post-install).

## Réponses
- **C'est quoi ?** Une appli portable, `RoboConfigurator.exe`, qui configure un PC juste après l'installation de Windows 10/11 : logiciels, nettoyage, thème sombre, Edge retiré, barre des tâches rangée, Office, activation.
- **Pour qui ?** Ceux qui réinstallent des PC (le leur, ceux de la famille, des clients) et refont toujours les mêmes clics.
- **Ce qui le distingue :** un seul exe, rien à installer, il suit le thème de Windows et reprend où il s'était arrêté.
- **Nouveautés mises en avant (v2.8) :** la page **Barre des tâches** (on coche l'invite de commandes et on la remonte juste avant PowerShell, la barre suit), l'étape BatteryHub, Office officiel dans la langue du PC et la page de résultat (badges NOUVEAU dans la fenêtre).
- **Vrai produit montré :** la vraie fenêtre « Configuration en cours » (étapes de `MainWindow.xaml.cs`, détail « Réglage n/47 » de CrapFixer, vrais noms de tweaks de `Wintweak2.ini`) et la vraie page Barre des tâches (`PinsPage` de `MainWindow.xaml` : case, nom, indication, flèches haut/bas).

## Identité visuelle
- Fond Windows 11 avec bloom, qui passe du clair au sombre quand CrapFixer applique « Enable Dark Theme » (la fenêtre de l'appli bascule avec, comme la vraie).
- Bleu Windows `#0078D4` / `#4cc2ff`, dégradé magenta → violet → bleu pour le titre.
- Polices : Segoe UI Variable (titres et appli), Cascadia Mono (lien GitHub).

## Storyboard
| # | Temps | Scène | Texte à l'écran | Son |
|---|---|---|---|---|
| 1 | 0–3,9 s | **Hook.** Bureau clair, les corvées tombent une à une. | « Windows vient de s'installer. », 5 corvées dont « Ranger la barre des tâches », « …et tu fais tout à la main ? » | Pad qui monte, ticks |
| 2 | 4–7,4 s | **Reveal.** Icône `RoboConfigurator.exe`, double-clic, titre. | « Un double-clic. Il fait le reste. » | Clics, le beat démarre |
| 3 | 7,5–14,3 s | **L'appli.** Fenêtre « Configuration en cours » : Ninite, BatteryHub (NOUVEAU, « Démarre avec Windows »), CrapFixer (Réglage 1→47, bascule en sombre), Edge, Barre des tâches (NOUVEAU, « Invite de commandes à côté de PowerShell... »), Office (NOUVEAU, « Microsoft 365 · français · 64 bits... »), Activation, Page de résultat (NOUVEAU). | Pastilles : « BatteryHub », « thème sombre », « Edge viré », « Office en français » | Ticks par étape, swell au passage en sombre |
| 4 | 14,4–20 s | **Nouveau · v2.8.** Page Barre des tâches (menu Poste / Applications / Barre des tâches / Options) : 6 épingles, l'invite de commandes décochée en bas, cochée puis remontée de trois crans jusqu'avant PowerShell (= ordre par défaut). Une barre des tâches Windows 11 en dessous suit la liste. | « Ta barre des tâches. Dans ton ordre. » / « L'invite de commandes, juste à côté de PowerShell. Tu coches, tu ranges, c'est fait. » | Souffle à l'arrivée des épingles, 4 notes montantes (coche + 3 clics) |
| 5 | 20,35–24,3 s | **Outro.** Pastille « v2.8 · BatteryHub · Office dans ta langue », titre, `RoboConfigurator.exe`, lien GitHub. | « Windows 10 & 11 · un seul exe, rien à installer » | Accord final, fade |

Affiche (`brag.jpg`, `brag.fr.jpg`, image 0 des vidéos) : 18,9 s, la page Barre des tâches dans l'ordre final.

## Régénérer
Dans `brag-output/work` : `VIDEO_LANG=en node capture.mjs frames` (ou `fr`), `python synth.py`, puis ffmpeg (images + `audio.wav` → `brag.mp4` / `brag.fr.mp4`). Les textes des deux langues sont dans l'objet `S` de `video.html`.
`README.md` affiche l'affiche `brag.jpg`, qui ouvre `brag.mp4` ; `README.fr.md` fait de même avec `brag.fr.jpg` et `brag.fr.mp4`. Pour un lecteur intégré, glisser le mp4 dans un commentaire de ticket sur github.com (sans l'envoyer) et mettre l'adresse user-attachments obtenue dans `<video src="..." controls muted></video>`.
