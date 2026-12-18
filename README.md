# D&D DM Toolkit

Kit d'outils pour Maître du Donjon (D&D) : dés, rencontres, ennemis, PNJ,
butin et facteur de puissance.

**Conventions de nommage.** Les commandes, fichiers et noms techniques sont
anglais (`DiceRoller`, `LootGenerator`, …). L'interface (application) est
française. La traduction automatique viendra plus tard.

## Application unique

Une seule application graphique (MonoGame, 1280×720, style livre de règles
D&D) réunit les six outils. Point d'entrée : `Program.cs`. Projet :
`DnD_DM_Toolkit.csproj` à la racine — les dossiers d'outils ne contiennent
que le code source, plus de projet par outil.

```
DnD_DM_Toolkit/
  DnD_DM_Toolkit.csproj   # le seul projet ; compile Core/ Ui/ Screens/ puis les outils
  conf/                   # configuration unique, un sous-dossier par outil
  Program.cs              # entrée de l'application
  Core/  Ui/  Screens/    # bibliothèque UI intégrée
  Dice_Roller/  CR_Calculator/  Loot_Generator/
  NPC_Generator/  Enemy_Generator/  Encouter_runner/
  PublishProfiles/
```

Lancer en développement :

```
dotnet run --project DnD_DM_Toolkit.csproj
```

## Builds

Exécutable autonome unique par plateforme (Linux x64, macOS arm64,
Windows x64) dans `publish/<plateforme>/`. Reconstruire avec
`PublishProfiles/publish.sh` (requiert le SDK .NET 10).

Des versions pré-compilées sont jointes aux
[releases GitHub](https://github.com/sanjamillo2010-dotcom/DnD_DM_Toolkit/releases).

## Big UI Update

Le plan de conversion outil par outil se trouve dans
[`Big UI Update.md`](./Big%20UI%20Update.md). La v1.0 (six exécutables
console, historique) reste téléchargeable sur GitHub.

## Idées

Les idées de nouveaux outils sont dans [`Ideas.md`](./Ideas.md).
