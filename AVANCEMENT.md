# État d'avancement

Dernière mise à jour : 13/12/2026. Dernière version publiée : [v2.7.0](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/tag/v2.7.0) ; dernière version du script PowerShell : [v1.3.0](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/tag/v1.3.0).

## État des étapes

| Étape | État | Testé en VM | Notes |
|---|---|---|---|
| Téléchargements | ✅ Fonctionne | Oui (v1.0.0) | Liens Nextcloud valides (nextcloud.robocnop.be depuis la v2.6.2), Ninite depuis ninite.com, 3 essais par fichier |
| Ninite | ✅ Fonctionne | Oui (v1.0.0) | Cliquer sur **Close** à la fin |
| CrapFixer | ✅ Fonctionne | Oui (v1.0.0) | 47 tweaks recommandés (46 sur Win10) + thème sombre, 13 applis supprimées |
| Edge | ❌ Bloqué en v2.4.0 | Oui (PC réel, v2.4.0) | Code 532 sur Edge 155, même depuis les Paramètres. Contournement dans la v2.5.0, à valider |
| BatteryHub | ⚠️ À valider | Non | v2.8.0 : installateur v1.5.1 (SHA-256 vérifié) en silencieux pour le compte qui lance l'application (lancée avec les identifiants d'un autre administrateur, c'est ce compte-là : l'avertissement « Compte différent » le signale), démarrage avec Windows. Passée s'il est déjà installé |
| File Converter | ✅ Fonctionne en sandbox | Oui (Windows Sandbox, v2.9.0) | MSI v2.2 signé, SHA-256 vérifié, installé en silence pour tous les comptes |
| Gestionnaire de fichiers | ✅ Fonctionne en sandbox | Oui (Windows Sandbox, v2.9.0) | Explorateur ou RustyFiles 1.2.1 (SHA-256 vérifié), aller-retour testé avec `tests\sandbox-filemanager.ps1`. Reste à voir sur un vrai PC : démarrage sans droits admin et épingle après redémarrage |
| Barre des tâches | ⚠️ À valider | Non | Stratégie « Disposition de l'écran de démarrage » (`C:\ProgramData\RoboConfigurator\BarreDesTaches.xml`). Épingles au choix depuis la v2.8.0 (par défaut Explorateur, Firefox, Invite de commandes, PowerShell, Paramètres, Panneau de configuration), plus alignement, recherche, Affichage des tâches et widgets. Testé sur PC réel en v2.4.0 (sans Paramètres ni Panneau de configuration) : OK, mais Terminal absent des épingles relevées |
| Office | ⚠️ À valider | Interrompu | v2.8.0 : installateur officiel de Microsoft (c2rsetup.officeapps.live.com) dans la langue du PC, signature vérifiée sur x64 et x86. La VM avait planté pendant l'installation (voir plus bas) |
| Activation | ⚠️ À valider | Non atteint | Clé fournie, sinon clé OEM du BIOS. Lecture de la clé OEM testée (absente sur un PC monté) |
| Assistant de configuration | ⚠️ À valider | Non | Tout est demandé au début, puis le script tourne seul. Menu testé avec des réponses simulées |
| Renommage du PC | ⚠️ À valider | Non | Choisi dans l'assistant, appliqué au redémarrage |
| Nettoyage | ⚠️ À valider | Non | Activé par défaut : supprime `C:\RoboConfigurator` avant le redémarrage, sauf si une étape a échoué |
| Redémarrage automatique | ⚠️ À valider | Non | 60 secondes après la fin, annulable avec `shutdown /a` |
| Rapport du poste | ⚠️ À valider | Non | Testé seul sur un PC réel sans droits admin : OK. Secure Boot et TPM restent à vérifier en admin |
| Page de résultat | ⚠️ À valider | Non | v2.8.0 : HTML sur le Bureau, ouvert tout de suite ou après le redémarrage (RunOnce). Ouverture testée en simulation |

## Historique

- **v1.0.0** : première version. Premier test en VM : téléchargements, Ninite et CrapFixer OK.
- **v1.1.0** : optimizerDuck est remplacé par une désinstallation automatique d'Edge.
  - optimizerDuck 2.27.6 se lançait mais restait en arrière-plan sans afficher son interface.
  - D'après son code source, il ne désinstalle pas vraiment Edge : il le classe seulement parmi les applis « à risque » de sa liste de bloatwares.
  - Le script utilise désormais le désinstalleur officiel d'Edge (méthode WinUtil de Chris Titus : faux `MicrosoftEdge.exe` dans `SystemApps`, puis `setup.exe --uninstall --system-level --force-uninstall`). WebView2 est conservé.
- **v1.1.1** : ajout de ce fichier d'état d'avancement et de la vidéo de présentation. Le script est identique à la v1.1.0.
- **v1.2.0** : à la fin, le script propose de renommer le PC avant le redémarrage et génère un rapport du poste (matériel, Windows, réseau, résultat des étapes).
- **v1.3.0** (dernière version en script PowerShell) : assistant de configuration au démarrage (nom du PC, étapes, tweaks, clé Windows, redémarrage). Une fois validé, le script tourne seul jusqu'au redémarrage. Lecture de la clé OEM du BIOS (affichée dans l'assistant et le rapport, installée automatiquement si aucune clé n'est fournie).
- **v2.0.0** : le script devient une application portable `RoboConfigurator.exe` (C# / WPF sur .NET Framework 4.7.2, fourni avec Windows).
  - Interface au style de Windows 11 avec WPF-UI : thème clair/sombre et couleur d'accent de Windows, Mica, cartes façon Paramètres.
  - Un seul fichier (2,7 Mo) : les bibliothèques sont intégrées avec Costura ; manifeste administrateur (plus besoin de `Lancer.bat`).
  - Mêmes étapes et même logique que le script, mêmes fichiers dans `C:\RoboConfigurator` (configuration, étapes faites, journal) et mêmes options (`-Skip`, `-AllTweaks`, `-WindowsKey`, `-Reset`).
  - Nouveautés : suivi de chaque étape en direct (avancement des téléchargements, tweak en cours), journal dans l'application, compte à rebours de redémarrage annulable, mode `-Simulation`, fichiers intégrables dans l'exe pour fonctionner sans Internet (`payloads\`).
  - Testé sur PC réel en mode simulation (interface, déroulement, rapport). Les étapes réelles restent à valider en VM.
- **v2.1.0** : option « Nettoyer à la fin » (activée par défaut). Avant le redémarrage, le dossier `C:\RoboConfigurator` (téléchargements, configuration, journal) est supprimé ; ce qui est verrouillé part au redémarrage. Le dossier est conservé si une étape échoue. Le rapport reste sur le Bureau.
- **v2.2.0** : nouvelle étape « Barre des tâches » (cochée par défaut) : épingle Explorateur, Firefox, Terminal et PowerShell dans cet ordre, à la place des épingles de Windows, via la stratégie « Disposition de l'écran de démarrage » (appliquée à l'ouverture de session suivante). Journal détaillé de la désinstallation d'Edge : région Windows, entrée des programmes installés, processus `msedge`, code de retour du désinstalleur, et copie de `msedge_installer.log` dans `C:\RoboConfigurator\edge-desinstallation.log`.
- **v2.3.0** : application en anglais et en français. Elle s'affiche en français si Windows est en français, en anglais sinon (option `-Lang en|fr` pour forcer). L'interface, le journal (`log.txt` / `journal.txt`) et le rapport du poste (`Report-...` / `Rapport-...`) suivent la langue. README anglais (`README.md`) et français (`README.fr.md`), vidéo de présentation dans les deux langues. Testé sur PC réel en mode simulation dans les deux langues (interface, déroulement, rapport).
- **v2.4.0** :
  - Option « Édition de Windows » (Garder / Pro / Famille, ou `-Edition Pro|Home`) utilisée par l'étape Activation. Famille → Pro se fait avec `changepk.exe` (clé fournie, sinon clé générique Pro de Microsoft) ; l'étape est alors marquée « à terminer après le redémarrage » et l'activation reprend au lancement suivant. Pro → Famille est signalé (réinstallation nécessaire). Une clé OEM Famille n'est pas utilisée pour activer Pro.
  - Journal beaucoup plus détaillé pour comprendre un échec : diagnostic au démarrage (version, édition, droits, langue, région, espace libre, configuration), durée de chaque étape, exceptions complètes (type, HRESULT, code Win32, exceptions internes, début de la pile), code de retour et durée de chaque programme lancé, tweak / appli CrapFixer en cause, état de la licence (`slmgr /dli`) avant et après l'activation. Les clés de produit sont masquées dans le journal.
  - Option « Nettoyer même en cas d'erreur » (`-ForceCleanUp`) : le dossier de travail est supprimé même si une étape a échoué, et une copie du journal est laissée sur le Bureau.
  - Barre des tâches : l'étape disait « Terminée » alors que rien ne changeait. Cause : elle écrivait seulement la stratégie, que Windows n'applique qu'à l'ouverture de session suivante, et un profil déjà utilisé garde ses épingles. Désormais, la stratégie est aussi écrite côté utilisateur, la disposition est copiée dans le profil actuel, les anciennes épingles sont sauvegardées (`C:\ProgramData\RoboConfigurator\Sauvegarde-barre-des-taches`) puis effacées, l'explorateur est relancé, et le résultat est vérifié : l'étape passe en « À vérifier » si les épingles n'apparaissent pas encore.
  - Désinstallation d'Edge : en VM (Edge 155), le désinstalleur sortait en 3 s avec le code 532 (non documenté) sans écrire de journal. Il est maintenant lancé avec les mêmes arguments que l'`UninstallString` d'Edge (`--msedge --channel=stable --verbose-logging` en plus), et `EdgeUpdateDev\AllowUninstall` est mis à 1 (vues 64 et 32 bits) avant la désinstallation. À revalider en VM.
  - Testé en simulation sur PC réel (interface, journal, options). Le changement d'édition et la barre des tâches restent à valider en VM.

- **v2.5.0** (testée d'abord en pré-version v2.5.0-beta.1, branche `beta`) :
  - Désinstallation d'Edge : sur un PC réel (POSTE6, Windows 11 25H2, Edge 155, région BE), le désinstalleur refuse toujours avec le code 532 (« Uninstall was blocked for this product », « Stable is not uninstallable for process »), y compris depuis les Paramètres de Windows. Depuis Windows 11 24H2, `setup.exe` n'accepte la désinstallation que si son processus parent fait partie d'une liste autorisée : la méthode WinUtil ne suffit plus. `setup.exe` est maintenant lancé par une copie de `cmd.exe` nommée `dllhost.exe` (méthode d'ave9858), et `experiment_control_labels` est supprimé de `EdgeUpdate\ClientState` avant. Le code 532 est expliqué dans le journal. À valider sur PC réel.
  - Barre des tâches : Paramètres et Panneau de configuration sont épinglés après PowerShell.
  - La branche `beta` est compilée par la CI.

- **v2.6.0** :
  - Avertissement de mise à jour : au lancement, l'application compare sa version à la dernière release GitHub (pré-versions exclues). Si elle est plus ancienne, un bandeau propose de télécharger le dernier `RoboConfigurator.exe`. Sans Internet, rien n'est affiché (une ligne dans le journal).
  - Menu à gauche : **Poste** (nom du PC, étapes), **Applications** (choix des applis Ninite), **Options**.
  - Choix des applis Ninite : environ 80 applis de ninite.com, la sélection par défaut est déjà cochée. Une autre sélection télécharge un installateur généré par ninite.com (`Ninite-<empreinte>.exe`). Option `-Apps`. Testé en simulation (interface, enregistrement de la sélection) ; l'installation d'une sélection personnalisée reste à valider sur un vrai PC.
- **v2.6.1** :
  - Page Applications : le logo de chaque appli est affiché à gauche de son nom. Les 84 icônes viennent de ninite.com et sont intégrées à l'exe (`Assets/AppIcons`), elles s'affichent donc hors ligne.
  - Commentaires du code relus : ceux qui paraphrasaient le code sont retirés, celui de la méthode Edge est corrigé.
  - Documentation et vidéos de présentation mises à jour pour la v2.6.
- **v2.6.2** :
  - Le Nextcloud a changé d'adresse : CrapFixer, Office et MAS sont téléchargés depuis `nextcloud.robocnop.be` (à la place de `nextcloud.robocnop.freeddns.org:4444`).
  - Ninite n'est plus hébergé sur le Nextcloud : la sélection par défaut est aussi téléchargée sur ninite.com, comme les autres sélections. Un `Ninite.exe` déposé dans `payloads\` reste intégré à l'exe.

## v2.7.0 : améliorations après l'audit

Audit du code dans [AUDIT.md](AUDIT.md), puis corrections, un sujet par commit. Testées d'abord en pré-version v2.7.0-beta.1, puis publiées dans la [v2.7.0](https://github.com/Robocnop/Robo-s-Ultimate-Windows-configurator/releases/tag/v2.7.0). Non validées sur un vrai poste : voir la liste ci-dessous.

- **Tests** : projet xUnit `tests\RoboConfigurator.Tests` (121 tests : .ini CrapFixer, configuration, options, versions, masquage des clés, téléchargements, nettoyage, déroulement complet en simulation sans fenêtre). `build.ps1 -Test` lance aussi le test de fumée ; la CI lance les deux. L'exe ne change pas de taille (3,0 Mo) et la compilation échoue au-delà de 4 Mo.
- **Sécurité** : `C:\RoboConfigurator` réservé aux administrateurs et à SYSTEM ; le nettoyage ne suit plus les jonctions ; signature numérique de Ninite et d'Office vérifiée, format de CrapFixer et de MAS vérifié ; clé Windows chiffrée (DPAPI) dans le fichier de reprise et retirée après l'activation ; programmes Windows lancés par leur chemin complet ; liens de mise à jour limités à github.com.
- **Reprise et robustesse** : une étape « à vérifier » qui n'a pas atteint son but (Windows non activé, Ninite fermé avec une erreur) n'est plus marquée faite ; délai maximum sur chaque programme lancé ; faux fichiers d'Edge supprimés après une coupure ; fichier de reprise écrit de façon sûre ; échec immédiat d'OfficeSetup détecté ; une erreur inattendue mène toujours à l'écran de fin.
- **Téléchargements** : attente de 5 s puis 15 s, taille reçue vérifiée, messages clairs (pas d'Internet, lien introuvable...).
- **Interface** : bouton « Arrêter après cette étape », une seule instance à la fois, fenêtre adaptée aux petits écrans, bouton Démarrer jamais bloqué par WMI, avertissement si le compte de l'application n'est pas celui de la session.
- **Rapport et journal** : état réel de chaque étape avec son détail ; noms d'étapes traduits ; journal unique même en changeant de langue.
- **Simulation** : `-SimulateFail` pour voir les écrans d'erreur ; liens de téléchargement vérifiés ; Edge et barre des tâches détaillés.

Vérifié ici, sur le PC de développement : compilation, 121 tests, test de fumée, passages en `-Simulation` dans la fenêtre (démarrage, arrêt demandé, échecs simulés, une seule instance), liens de téléchargement actuels (HTTP 200), signatures des fichiers actuels de Ninite et d'Office.

### À valider à la main (jamais testé sur un vrai PC à configurer)

1. **Droits de `C:\RoboConfigurator`** : après un lancement réel, `icacls C:\RoboConfigurator` ne doit montrer que les administrateurs et SYSTEM. Vérifier que Ninite, Office et MAS se lancent toujours depuis ce dossier, et que le bouton « Ouvrir le dossier » fonctionne (l'explorateur peut demander une confirmation).
2. **Nettoyage** : dossier supprimé à la fin, fichiers verrouillés supprimés au redémarrage.
3. **Signatures** : téléchargement réel de Ninite (sélection par défaut et sélection personnalisée) et d'OfficeSetup acceptés ; un fichier remplacé doit être refusé puis retéléchargé.
4. **Délais maximum** : désinstallation d'Edge, `slmgr /ato`, `changepk`, MAS et OfficeSetup doivent finir sous leur limite sur un PC normal (10, 5, 15, 15 et 60 min).
5. **Codes de retour** : Ninite renvoie-t-il bien 0 quand tout est installé ? OfficeSetup renvoie-t-il 0 ? Sinon, l'étape repasserait à chaque lancement.
6. **Fin de l'installation d'Office** : `VersionToReport` de Click-to-Run présent, et `OfficeC2RClient` qui se termine à la fin de l'installation.
7. **Activation** : clé chiffrée relue après le redémarrage Famille → Pro ; clé retirée du fichier après l'activation ; étape réessayée au lancement suivant si Windows n'est pas activé.
8. **Arrêter après cette étape** pendant une vraie étape longue (Office).
9. **Paquets provisionnés** : `Get-AppxProvisionedPackage` nécessite les droits administrateur (non testable ici) ; vérifier qu'un nouveau compte ne récupère plus les applis supprimées.
10. **Compte différent** : lancer l'application avec les identifiants d'un autre administrateur et vérifier l'avertissement.
11. **Petit écran** : 1366 × 768 et 1024 × 768 (pilote graphique de base), bouton Démarrer visible.
12. **Barre des tâches** : effet réel de `LockedStartLayout = 1` (l'utilisateur peut-il encore épingler ?). Les noms des épingles relevées sont en partie traduits (« Interpréteur de commandes Windows ») : corrigé en v2.8.0, les épingles sont reconnues par la cible de leur raccourci.
13. Tout ce qui figure déjà dans « État des étapes » ci-dessus (Edge sur 24H2, Office, Activation, renommage, redémarrage).

## v2.8.0 : BatteryHub, barre des tâches personnalisable, Office officiel, page de résultat

- **BatteryHub** : nouvelle étape (après Ninite) qui installe [Wireless-Device-Battery-Monitor](https://github.com/imacnop/Wireless-Device-Battery-Monitor) v1.5.1 pour le compte de la session, en silencieux, avec le démarrage avec Windows. L'installateur n'est pas signé : son SHA-256 est figé dans l'exe (celui du `SHA256SUMS.txt` signé de la version). BatteryHub se met ensuite à jour tout seul.
- **Barre des tâches** : nouvelle page pour choisir les épingles et leur ordre (flèches), ajouter n'importe quel raccourci du menu Démarrer, et régler l'alignement, la recherche, le bouton Affichage des tâches et les widgets (« ne pas changer » par défaut). Par défaut, l'**invite de commandes** remplace Terminal, juste à côté de PowerShell ; le raccourci est vérifié (`cmd.exe`). Les épingles sont reconnues par la cible de leur raccourci, plus par leur nom (traduit selon la langue). Option `-Pins`.
- **Office** : plus de Nextcloud. Installateur Click-to-Run officiel de Microsoft (liens recensés par massgrave.dev), signature Microsoft vérifiée, dans la langue de Windows (fr-BE → fr-fr, repli en-us) et en 64 bits sur un Windows 64 bits (x64 aussi sur ARM64, Microsoft ne publiant pas de lien arm64). Choix du produit (Microsoft 365 Apps par défaut, Office 2024 / 2021) et de la langue dans les Options.
- **Page de résultat** (activée par défaut) : page HTML locale sur le Bureau, avec le bilan, l'état de chaque étape, le rapport complet et un remerciement. Ouverte tout de suite, ou à l'ouverture de session qui suit le redémarrage.
- **Exporter / Importer** les réglages (sans nom de PC ni clé Windows) pour configurer plusieurs PC à l'identique.
- **Tests** : 146 tests unitaires. `tests\sandbox.ps1` lance le vrai exe dans Windows Sandbox.

Vérifié ici : compilation, 146 tests, passage complet en `-Simulation` piloté par UI Automation (pages Barre des tâches et Options, déroulement, page de résultat générée et ouverte), lien et SHA-256 de BatteryHub, liens et signatures d'Office (fr-fr x64, de-de x86). **Pas encore testé en vrai** (Windows Sandbox désactivé sur le PC de développement) : installation de BatteryHub, épingles et réglages de la barre des tâches, installation d'Office depuis Microsoft, ouverture de la page après redémarrage.

## v2.9.0 : gestionnaire de fichiers (RustyFiles), File Converter

- **File Converter** : nouvelle étape (après BatteryHub, activée par défaut) qui installe [File Converter](https://github.com/Tichau/FileConverter) v2.2 pour tous les comptes : MSI officiel, signature (« Open Source Developer, Allard Adrien ») et SHA-256 vérifiés, `msiexec /qn`. Passée s'il est déjà installé (il propose lui-même ses mises à jour). Windows 64 bits seulement ; sans .NET Framework 4.8 (Windows 10 avant 1903), l'étape est « non faite » et réessayée au lancement suivant. Une autre installation en cours (code 1618) la fait aussi réessayer.

- **Gestionnaire de fichiers** : nouvelle étape (avant Barre des tâches) et choix dans les Options : l'Explorateur de Windows, ou [RustyFiles](https://github.com/gelenmedya/rustyfiles) à sa place (Windows 11 uniquement). Option `-FileManager explorer|rustyfiles`.
  - RustyFiles : installateur Velopack v1.2.1 (non signé : SHA-256 figé dans l'exe, x64 et ARM64), installé en silence pour le compte de la session ; il se met ensuite à jour tout seul. L'étape écrit les mêmes clés que son réglage « Définir comme gestionnaire de fichiers par défaut » (`HKCU\Software\Classes\Folder\shell\open|explore`, le CLSID de Win+E), active dans `settings.toml` la récupération des fenêtres de l'Explorateur et l'arrière-plan, le démarre avec Windows (`Run\rustyfiles --background`, comme lui) et le lance tout de suite avec les droits de la session. Un autre programme qui ouvre déjà les dossiers (`Directory\shell`) est laissé en place, avec un avertissement.
  - L'Explorateur reste accessible : raccourci **Explorateur de fichiers (classique)** dans le menu Démarrer (`explorer.exe ::{20D04FE0-…}`, « Ce PC » : RustyFiles ne récupère pas cette fenêtre).
  - Barre des tâches : l'épingle de l'Explorateur représente le gestionnaire choisi. Relancée seule, l'étape remplace cette épingle dans la disposition déjà posée (verrouillée par la stratégie), sans toucher aux autres ni à leur ordre ; les épingles d'avant sont sauvegardées dans `Sauvegarde-avant-gestionnaire-de-fichiers`.
  - Retour à l'Explorateur : seules les clés qui lancent RustyFiles sont retirées (et un `Directory\shell` qu'il aurait remplacé est remis), la récupération est désactivée, le démarrage avec Windows et sa tâche planifiée retirés, le raccourci classique supprimé. RustyFiles reste installé.
  - Sans `-FileManager`, le choix proposé est le gestionnaire déjà en place : un lancement avec les réglages par défaut ne le change pas. La ligne de `etapes-terminees.txt` porte le choix (`FileManager:rustyfiles`) : changer d'avis refait l'étape.
- **Tests** : 167 tests unitaires (registre testé dans une clé à part, jamais `Software\Classes`). `tests\sandbox-filemanager.ps1` lance le vrai exe trois fois dans Windows Sandbox (RustyFiles + barre des tâches, retour à l'Explorateur, de nouveau RustyFiles), clique Démarrer par UI Automation et relève le registre, les réglages, les épingles et ce qui s'ouvre vraiment.

Vérifié dans Windows Sandbox (Windows 11 24H2) : installation et SHA-256, clés, réglages, démarrage, épingle en première position, `explorer.exe C:\Windows` ouvert dans RustyFiles puis dans l'Explorateur après le retour, raccourci classique ouvrant « Ce PC » dans l'Explorateur, aller-retour complet. **Pas vérifiable dans la sandbox** : le démarrage de RustyFiles sans droits d'administrateur (l'explorateur de la sandbox est lui-même élevé) et l'épingle après un vrai redémarrage.

## Problèmes connus

### Écran bleu WHEA_UNCORRECTABLE_ERROR dans la VM pendant l'installation d'Office

Ce n'est probablement pas lié au script : c'est Windows, dans la VM, qui s'est figé, et les journaux de VMware ne montrent aucun plantage de VMware lui-même.

- Côté hôte, le microcode du processeur i7-14700F est `0x12F` (version corrigée) et le BIOS est Gigabyte F17 de juin 2026. Aucune erreur matérielle réelle n'a été relevée.
- Cause probable : VMware tourne en mode **ULM**, c'est-à-dire par-dessus Hyper-V, parce que la sécurité basée sur la virtualisation (VBS / Intégrité de la mémoire) est active sur l'hôte. Ce mode est connu pour être instable avec les processeurs hybrides.
- À essayer : désactiver l'accélération 3D, décocher les options de virtualisation du processeur (VT-x/EPT, IOMMU, compteurs de performance) et passer à 2 processeurs. En dernier recours, désactiver l'Intégrité de la mémoire sur l'hôte.

## Environnement de test

- La VM de test a été supprimée. Elle était entièrement chiffrée à cause du TPM virtuel : lors de la recréation, choisir de ne chiffrer que les fichiers du TPM.
- Une ISO d'outils, `Robo-Outils-v2.iso`, contient FlyOOBE 3.03.100 (avec les Setup Actions) et le dossier `RoboConfigurator`. Elle se branche comme second lecteur CD.
- FlyOOBE se lance depuis l'écran de configuration de Windows (OOBE) : Shift + F10, puis `E:\Flyoobe.exe`. Il ne fonctionne pas sur l'écran de langue de l'installateur, car .NET 4.8 y est absent.

## Prochaines étapes

1. Recréer la VM avec les réglages ci-dessus.
2. Tester la v2.5.0 sur POSTE6 (étapes Edge et Barre des tâches, sans nettoyage forcé).
3. Lancer `RoboConfigurator.exe -Reset` et valider toutes les étapes avec l'application (Ninite, CrapFixer, désinstallation d'Edge).
4. Valider l'installation d'Office et l'étape Activation.
5. Valider le renommage, le redémarrage automatique et relire le rapport généré (Secure Boot et TPM en admin).
6. Corriger et publier une v2.0.1 si une étape pose problème.
