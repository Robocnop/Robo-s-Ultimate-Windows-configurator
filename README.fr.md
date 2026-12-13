<div align="center">

<img src="docs/icon.png" width="96" alt="">

# Robo's Ultimate Windows Configurator

**Un double-clic après l'installation de Windows 10 ou 11 : le PC se configure tout seul.**

[![Version](https://img.shields.io/github/v/release/Robocnop/Robo-s-Ultimate-Windows-configurator?label=version&color=0078D4)](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/latest)
[![Téléchargements](https://img.shields.io/github/downloads/Robocnop/Robo-s-Ultimate-Windows-configurator/total?label=t%C3%A9l%C3%A9chargements&color=2ea043)](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases)
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows11&logoColor=white)
![.NET Framework 4.7.2](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![Portable](https://img.shields.io/badge/portable-un%20seul%20exe-2ea043)
![English | Français](https://img.shields.io/badge/langue-English%20%7C%20Fran%C3%A7ais-lightgrey)
[![License: GPL v3](https://img.shields.io/badge/licence-GPLv3-blue)](LICENSE)

[Télécharger](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/latest) ·
[Utilisation](#utilisation) ·
[Ce que fait l'application](#ce-que-fait-lapplication) ·
[Options](#options-en-ligne-de-commande) ·
[Après le passage](#recommandé-après-le-passage) ·
[Contribuer](CONTRIBUTING.md)

<img src="https://flagcdn.com/20x15/gb.png" width="20" height="15" alt="EN"> [Read in English](README.md)

</div>

<table>
<tr>
<td width="40%">
<video src="https://github.com/user-attachments/assets/23e39faa-5ba2-4ee0-ae71-06377179424b" controls muted></video>
</td>
<td>

### En bref

- **Logiciels** via Ninite : 7-Zip, Chrome, Firefox, Foxit Reader et Notepad++ par défaut, plus ou moins
  les applis choisies parmi environ 80.
- **Nettoyage** : tweaks recommandés de CrapFixer, thème sombre, applis inutiles supprimées.
- **Edge** désinstallé proprement, WebView2 conservé.
- **Barre des tâches** rangée comme vous le voulez : par défaut Explorateur, Firefox, Invite de commandes,
  PowerShell, Paramètres, Panneau de configuration.
- **BatteryHub** : niveau de batterie des souris, casques et manettes sans fil dans la barre des tâches.
- **File Converter** : convertir et compresser images, audio, vidéo et documents depuis leur menu clic droit.
- **Gestionnaire de fichiers** au choix : l'Explorateur de Windows, ou [RustyFiles](https://github.com/gelenmedya/rustyfiles)
  à sa place (dossiers, Win+E, barre des tâches), l'Explorateur restant à portée de main. Changeable à tout moment.
- **Office** installé depuis les serveurs officiels de Microsoft, dans la langue du PC, et **Windows activé** (clé
  fournie ou clé OEM du BIOS).
- **Rapport du poste** sur le Bureau et **page de résultat** ouverte dans le navigateur, renommage du PC, nettoyage
  et redémarrage.

Une seule application portable, sans rien à installer, avec une interface au style de Windows 11 :
thème clair ou sombre et couleur d'accent repris de Windows, effet Mica. Elle s'affiche en français sur un
Windows en français, en anglais sinon.

Interrompue ? Au lancement suivant, elle reprend là où elle s'était arrêtée. Plus à jour ? Elle prévient
quand un exe plus récent est disponible.

</td>
</tr>
</table>

## Utilisation

1. [Télécharger `RoboConfigurator.exe`](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/latest)
   et le copier sur le PC (clé USB, etc.).
2. Double-cliquer dessus et accepter la demande administrateur.
3. Régler la configuration, puis cliquer sur **Démarrer**.

Au démarrage, l'application affiche le poste (nom, modèle, version de Windows, activation) et permet de tout
régler depuis le menu de gauche :

- **Poste** : nouveau nom du PC et étapes à faire.
- **Applications** : applis installées par Ninite, chacune affichée avec son logo. La sélection par défaut est
  déjà cochée ; on peut en ajouter ou en retirer (navigateurs, messagerie, multimédia, utilitaires, outils de
  développement...).
- **Barre des tâches** : ce qui est épinglé et dans quel ordre (Explorateur, Firefox, Chrome, Notepad++, Invite de
  commandes, PowerShell, Terminal, Paramètres, Panneau de configuration). Par défaut, l'invite de commandes est juste à
  côté de PowerShell.
  Sous les épingles : alignement, recherche, bouton Affichage des tâches et widgets (chacun peut rester inchangé).
  **Ajouter un raccourci...** épingle n'importe quelle autre appli depuis son raccourci du menu Démarrer.
- **Options** : tweaks CrapFixer (recommandés ou tous), gestionnaire de fichiers (Explorateur ou RustyFiles), clé et
  édition de Windows, version et langue d'Office, page de résultat, redémarrage et nettoyage à la fin.

**Exporter** / **Importer** (en bas à gauche) enregistrent ces réglages dans un fichier et les rechargent sur le PC
suivant ; le nom du PC et la clé Windows ne sont jamais exportés.

Si une clé Windows est enregistrée dans le BIOS, elle est signalée. Si une version plus récente de l'application
est sortie, un bandeau propose de télécharger le dernier `RoboConfigurator.exe`.

<table>
<tr>
<td width="33%"><img src="docs/fr/capture-configuration.png" alt="Écran de configuration"></td>
<td width="33%"><img src="docs/fr/capture-applications.png" alt="Choix des applis Ninite"></td>
<td width="33%"><img src="docs/fr/capture-execution.png" alt="Configuration en cours"></td>
</tr>
<tr>
<td align="center"><sub>Configuration du poste</sub></td>
<td align="center"><sub>Applications</sub></td>
<td align="center"><sub>Configuration en cours</sub></td>
</tr>
</table>

Une fois lancée, la configuration se déroule seule jusqu'à la fin : seul Ninite demande de cliquer sur
**Close**. Chaque étape affiche son avancement, et un journal détaillé est consultable dans l'application.

> [!TIP]
> Si l'application est interrompue, elle recharge la configuration au lancement suivant et passe les étapes
> déjà faites (marquées « Déjà faite »). Le bouton **Tout recommencer** oublie ce qui a été fait.

## Ce que fait l'application

| Étape | Ce qu'elle fait | Automatique ? |
|---|---|---|
| **Ninite** | Installe les applis choisies dans **Applications** (par défaut 7-Zip, Chrome, Firefox, Foxit Reader et Notepad++) | Oui, cliquer sur **Close** à la fin |
| **BatteryHub** | Installe [BatteryHub](https://github.com/imacnop/Wireless-Device-Battery-Monitor) pour le compte connecté (installation silencieuse, SHA-256 vérifié) et le lance avec Windows : niveau de batterie des souris, casques, claviers et manettes sans fil dans la barre des tâches. Passée s'il est déjà installé (il se met à jour tout seul) | Entièrement |
| **File Converter** | Installe [File Converter](https://github.com/Tichau/FileConverter) pour tous les comptes (MSI officiel, signature et SHA-256 vérifiés, Windows 64 bits, demande .NET Framework 4.8) : convertir et compresser les fichiers depuis leur menu clic droit. Passée s'il est déjà installé | Entièrement |
| **CrapFixer** | Applique les tweaks recommandés et le thème sombre, supprime les applis inutiles (Candy Crush, Skype, Bing News...) | Entièrement |
| **Edge** | Désinstalle Edge avec son désinstalleur officiel (lancé par un processus renommé pour passer le blocage de Windows 11 24H2), WebView2 conservé | Entièrement |
| **Gestionnaire de fichiers** | Selon le choix fait dans **Options**. **RustyFiles** (Windows 11) : l'installe pour le compte connecté (installateur officiel, SHA-256 vérifié ; passé s'il est déjà installé, il se met à jour tout seul), en fait le gestionnaire de fichiers (dossiers, Win+E, fenêtres de l'Explorateur ouvertes par les autres programmes), le lance avec Windows et le met à la place de l'Explorateur dans la barre des tâches ; **Explorateur de fichiers (classique)** est ajouté au menu Démarrer. **Explorateur** : rend tout cela à l'Explorateur si RustyFiles était en place (RustyFiles reste installé) | Entièrement |
| **Barre des tâches** | Épingle ce qui est choisi dans **Barre des tâches**, dans cet ordre (par défaut Explorateur, Firefox, Invite de commandes, PowerShell, Paramètres, Panneau de configuration ; les épingles de Windows sont retirées). Appliqué tout de suite à la session en cours (les anciennes épingles sont sauvegardées), et pour chaque compte à l'ouverture de session | Entièrement |
| **Office** | Télécharge l'installateur Click-to-Run officiel de Microsoft (liens recensés par [massgrave.dev](https://massgrave.dev/office_c2r_links), signature Microsoft vérifiée) : Microsoft 365 Apps par défaut, ou Office 2024 / 2021, dans la langue de Windows (ou celle choisie), en 64 bits sur un Windows 64 bits. Attend ensuite la fin de l'installation | Entièrement |
| **Activation** | Peut d'abord passer Windows Famille en Pro (redémarrage, puis relancer l'application). Si Windows n'est pas activé : installe la clé fournie, sinon la clé OEM enregistrée dans le BIOS (PC de marque) | Oui |

Pour CrapFixer, l'application lit directement ses fichiers `Wintweak2.ini` et `Winappx.ini` et applique les
entrées cochées par défaut dans l'appli. Mettre à jour l'archive CrapFixer sur le Nextcloud suffit donc pour
mettre à jour les tweaks.

### Changer de gestionnaire de fichiers

Avec RustyFiles, l'Explorateur de Windows reste disponible : **Explorateur de fichiers (classique)** dans le menu
Démarrer l'ouvre sur « Ce PC » (ou `explorer.exe ::{20D04FE0-3AEA-1069-A2D8-08002B30309D}`).

Pour passer de l'un à l'autre à tout moment, relancer l'application, ne garder que l'étape **Gestionnaire de
fichiers**, choisir dans **Options**, puis **Démarrer** (désactiver **Redémarrer à la fin**, inutile ici). Ou en une
ligne :

```bat
RoboConfigurator.exe -FileManager rustyfiles -Skip Ninite,BatteryHub,FileConverter,CrapFixer,Edge,Taskbar,Office,Activation
RoboConfigurator.exe -FileManager explorer -Skip Ninite,BatteryHub,FileConverter,CrapFixer,Edge,Taskbar,Office,Activation
```

L'épingle change elle aussi si la barre des tâches a été posée par l'application (elle est alors verrouillée) ;
sinon, épingler RustyFiles depuis le menu Démarrer. Le choix vaut pour le compte qui lance l'application.
Sans `-FileManager`, l'application propose le gestionnaire déjà en place : un lancement avec les réglages par
défaut ne le change pas.

### À la fin

- **Renommage du PC** si un nouveau nom a été choisi (appliqué au redémarrage).
- **Rapport du poste** `Rapport-<nom>-<date>.txt`, copié sur le Bureau : nom, modèle, n° de série, BIOS,
  Secure Boot, TPM, version et activation de Windows, processeur, mémoire, disques et espace libre, carte
  graphique, cartes réseau (MAC / IP) et résultat de chaque étape.
- **Page de résultat** `Resultat-<nom>-<date>.html` sur le Bureau (activée par défaut) : ce qui s'est bien passé, ce
  qui est à vérifier, le rapport complet et un mot de remerciement. Elle s'ouvre dans le navigateur tout de suite,
  ou après le redémarrage si le PC redémarre.
- **Nettoyage** (activé par défaut) : le dossier de travail `C:\RoboConfigurator` est supprimé. Il est conservé
  si une étape a échoué, pour pouvoir la reprendre, sauf si **Nettoyer même en cas d'erreur** est activé (une
  copie du journal reste alors sur le Bureau).
- **Redémarrage** au bout de 60 secondes (activé par défaut), annulable ou avançable depuis l'application.

## Recommandé après le passage

Robo's Ultimate Windows Configurator fait ce dont toute installation neuve a besoin. Pour aller plus loin, ces
deux outils gratuits et open source valent le coup d'être lancés ensuite :

| Outil | Auteur | Pourquoi |
|---|---|---|
| [**CrapFixer**](https://github.com/builtbybel/CrapFixer) | [@Belim](https://github.com/Belim) ([builtbybel](https://github.com/builtbybel)) | L'application n'applique que les tweaks *recommandés* de CrapFixer. Ouvrir CrapFixer lui-même permet de passer en revue tous les autres tweaks et applis, et de choisir ce qui convient à ce PC. |
| [**optimizerDuck**](https://github.com/itsfatduck/optimizerDuck) | [@itsfatduck](https://github.com/itsfatduck) | Va plus loin sur les performances et la confidentialité : services, applis au démarrage, alimentation, télémétrie... |

> [!WARNING]
> Ne les télécharger que depuis leurs pages GitHub officielles ci-dessus, et créer un point de restauration
> avant d'appliquer un réglage dont on n'est pas sûr.

## Langue

L'application, son journal et le rapport du poste sont en **français** quand Windows est en français, en
**anglais** sinon. `-Lang fr` ou `-Lang en` force l'une ou l'autre.

## Options en ligne de commande

Les options pré-remplissent la configuration (depuis une invite de commandes ou un raccourci) :

```bat
RoboConfigurator.exe -Skip Office,Activation   :: désactiver des étapes (Ninite, BatteryHub, FileConverter, CrapFixer, Edge, FileManager, Taskbar, Office, Activation)
RoboConfigurator.exe -FileManager rustyfiles   :: gestionnaire de fichiers (explorer ou rustyfiles ; par défaut celui déjà en place)
RoboConfigurator.exe -Apps 7zip,chrome,vlc     :: applis installées par Ninite (identifiants de ninite.com)
RoboConfigurator.exe -Pins explorer,firefox,cmd,powershell   :: épingles de la barre des tâches, de gauche à droite (explorer, firefox, chrome, notepadplusplus, cmd, powershell, terminal, settings, controlpanel)
RoboConfigurator.exe -AllTweaks                :: sélectionner TOUS les tweaks CrapFixer, pas seulement les recommandés
RoboConfigurator.exe -WindowsKey XXXXX-XXXXX-XXXXX-XXXXX-XXXXX   :: clé Windows à installer si non activé
RoboConfigurator.exe -Lang en                  :: forcer la langue (en ou fr)
RoboConfigurator.exe -Edition Pro              :: édition de Windows voulue pour l'activation (Pro ou Home)
RoboConfigurator.exe -ForceCleanUp             :: nettoyer le dossier de travail même si une étape échoue
RoboConfigurator.exe -Reset                    :: oublier la configuration et les étapes faites, tout refaire
RoboConfigurator.exe -Simulation               :: parcourir l'application sans rien modifier sur le PC
RoboConfigurator.exe -Simulation -SimulateFail Edge,Activation:notdone   :: faire échouer des étapes exprès (fail, download, restart, notdone)
```

En simulation, les liens de téléchargement sont vérifiés (rien n'est téléchargé) et les étapes Edge et Barre des
tâches affichent ce qu'elles feraient sur ce PC.

## Compiler

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1          # compilation seule
powershell -ExecutionPolicy Bypass -File build.ps1 -Test    # compilation, tests unitaires et test de fumée
powershell -ExecutionPolicy Bypass -File tests\sandbox.ps1   # vrai déroulement de dist\RoboConfigurator.exe dans Windows Sandbox
```

Le script produit `dist\RoboConfigurator.exe` et s'arrête s'il dépasse 4 Mo. Il utilise le SDK .NET installé, ou en installe une copie
locale dans `%USERPROFILE%\.dotnet` (sans droits administrateur) s'il n'y en a pas.

- Code source : `src\RoboConfigurator` (C# / WPF, interface [WPF-UI](https://github.com/lepoco/wpfui),
  dépendances intégrées dans l'exe par [Costura](https://github.com/Fody/Costura)).
- Les liens de téléchargement sont en haut de `src\RoboConfigurator\Core\Payloads.cs`.
- Pour un exe qui fonctionne **sans Internet**, déposer les fichiers dans `payloads\` avant de compiler
  (voir [payloads/README.md](payloads/README.md)).
- La version Debug ne demande pas les droits administrateur : pratique pour tester l'interface avec
  `-Simulation`.

## Contribuer

Signalements de bugs, idées et pull requests sont les bienvenus, en français ou en anglais. Voir
[CONTRIBUTING.md](CONTRIBUTING.md) et le [code de conduite](CODE_OF_CONDUCT.md) (en anglais).

## Licence

Robo's Ultimate Windows Configurator est un logiciel libre, distribué sous la [licence publique générale GNU v3.0](LICENSE).
Vous pouvez l'utiliser, l'étudier, le partager et le modifier ; les versions modifiées que vous distribuez doivent
rester sous la même licence et être accompagnées de leur code source.

## Bon à savoir

- **Prérequis** : rien à installer. L'application utilise le .NET Framework 4.7.2+ fourni avec Windows 10
  (1803 et plus récents) et Windows 11 ; toutes les bibliothèques sont intégrées dans l'exe.
- **Session** : les réglages utilisateur (thème sombre, barre des tâches...) s'appliquent au compte qui lance
  l'application. La lancer depuis la session qui sera utilisée.
- **Fichiers** : tout est téléchargé dans `C:\RoboConfigurator`, avec un journal détaillé dans
  `journal.txt` (les clés de produit y sont masquées). La
  configuration y est enregistrée dans `configuration.json` (clé Windows comprise) pour pouvoir reprendre.
- **Ancienne version** : le script PowerShell (`Configurator.ps1` + `Lancer.bat`) reste disponible dans la
  [v1.3.0](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/tag/v1.3.0).
