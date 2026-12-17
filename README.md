# D&D DM Toolkit

Kit d'outils pour Maître du Donjon (D&D) : dés, rencontres, ennemis, PNJ,
butin et facteur de puissance.

**Conventions de nommage.** Les commandes, fichiers et noms techniques sont
anglais (`DiceRoller`, `LootGenerator`, …). L'interface (console et future UI)
est française. La traduction automatique viendra plus tard.

## Outils (console)

| Commande | Outil | Dossier |
| --- | --- | --- |
| `DiceRoller` | Lanceur de dés | `Dice_Roller/` |
| `CRCalculator` | Calculateur de facteur de puissance | `CR_Calculator/` |
| `EncounterRunner` | Préparation et suivi de combat | `Encouter_runner/` |
| `EnemyGenerator` | Recherche et génération d'ennemis | `Enemy_Generator/` |
| `LootGenerator` | Génération de butin par lieu | `Loot_Generator/` |
| `NPCGenerator` | Génération de personnages non joueurs | `NPC_Generator/` |

Chaque outil affiche son aide avec `--help`.

## Builds

Exécutables autonomes (Linux x64, macOS arm64, Windows x64) dans
`<Outil>/publish/<plateforme>/`. Reconstruire avec le `publish.sh` de
chaque dossier de projet (requiert le SDK .NET 10).

Des versions pré-compilées sont jointes aux
[releases GitHub](https://github.com/sanjamillo2010-dotcom/DnD_DM_Toolkit/releases).

| Commande | Outil | Exécutable Linux |
| --- | --- | --- |
| `DiceRoller` | Lanceur de dés | `Dice_Roller/publish/linux/DiceRoller` |
| `CRCalculator` | Calculateur de facteur de puissance | `CR_Calculator/publish/linux/CRCalculator` |
| `EncounterRunner` | Préparation et suivi de combat | `Encouter_runner/publish/linux/EncounterRunner` |
| `EnemyGenerator` | Recherche et génération d'ennemis | `Enemy_Generator/publish/linux/EnemyGenerator` |
| `LootGenerator` | Génération de butin par lieu | `Loot_Generator/publish/linux/LootGenerator` |
| `NPCGenerator` | Génération de personnages non joueurs | `NPC_Generator/publish/linux/NPCGenerator` |

Pour reconstruire toutes les versions Linux, macOS et Windows, exécutez le
`publish.sh` de chaque dossier de projet.

## Big UI Update

Un plan pour réunir tous les outils dans une seule application graphique
(MonoGame, style livre de règles D&D) se trouve dans
[`Big UI Update.md`](./Big%20UI%20Update.md). Les outils console restent
inchangés ; l'interface graphique réutilisera leur logique.

## Idées

Les idées de nouveaux outils sont dans [`Ideas.md`](./Ideas.md).
