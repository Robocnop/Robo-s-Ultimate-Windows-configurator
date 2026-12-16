# Fichiers intégrés à l'exe (optionnel)

Par défaut, l'application télécharge ses fichiers au moment de la configuration : Ninite depuis ninite.com, Office depuis les serveurs de Microsoft (dans la langue du PC), BatteryHub, File Converter, RustyFiles et CrapFixer depuis GitHub, et le script d'activation MAS depuis Azure DevOps (`massgrave`).

Pour un exe qui fonctionne **sans Internet**, déposer ici un ou plusieurs de ces fichiers avant de lancer `build.ps1` :

| Fichier | Étape |
|---|---|
| `Ninite.exe` | Ninite (sélection d'applis par défaut uniquement ; une autre sélection est toujours téléchargée sur ninite.com) |
| `CrapFixer.zip` | CrapFixer |
| `OfficeSetup.exe` | Office (remplace le téléchargement depuis Microsoft : la langue et la version choisies dans l'application sont alors ignorées) |
| `MAS.zip` (ou `MAS_AIO.cmd`) | Activation (script de secours) |

Les fichiers présents sont intégrés dans `RoboConfigurator.exe` et utilisés à la place du téléchargement.
Ils ne sont pas versionnés (voir `.gitignore`).
