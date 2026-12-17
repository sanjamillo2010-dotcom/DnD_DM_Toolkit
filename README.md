# D&D DM Toolkit

Kit d'outils pour Maître du Donjon (D&D) : dés, rencontres, ennemis, PNJ,
butin et facteur de puissance.

## Outils (console)

| Commande | Outil | Dossier |
| --- | --- | --- |
| `cr` | Calculateur de facteur de puissance | `CR_Calculator/` |
| `des` | Lanceur de dés | `Dice_Roller/` |
| `rencontre` | Préparation et suivi de combat | `Encouter_runner/` |
| `ennemi` | Recherche et génération d'ennemis | `Enemy_Generator/` |
| `butin` | Génération de butin par lieu | `Loot_Generator/` |
| `pnj` | Génération de personnages non joueurs | `NPC_Generator/` |

Chaque outil affiche son aide avec `--help`.

## Builds

Exécutables autonomes (Linux x64, macOS arm64, Windows x64) dans
`<Outil>/publish/<plateforme>/`. Reconstruire avec le `publish.sh` de
chaque dossier de projet (requiert le SDK .NET 10).

Des versions pré-compilées sont jointes aux
[releases GitHub](https://github.com/sanjamillo2010-dotcom/DnD_DM_Toolkit/releases).

## Big UI Update

Un plan pour réunir tous les outils dans une seule application graphique
(MonoGame, style livre de règles D&D) se trouve dans
[`Big UI Update.md`](./Big%20UI%20Update.md). Les outils console restent
inchangés ; l'interface graphique réutilisera leur logique.

## Idées

Les idées de nouveaux outils sont dans [`Ideas.md`](./Ideas.md).

| Commande | Outil | Exécutable Linux |
| --- | --- | --- |
| `cr` | Calculateur de facteur de puissance | `CR_Calculator/publish/linux/cr` |
| `des` | Lanceur de dés | `Dice_Roller/publish/linux/des` |
| `rencontre` | Préparation et suivi de combat | `Encouter_runner/publish/linux/rencontre` |
| `ennemi` | Recherche et génération d'ennemis | `Enemy_Generator/publish/linux/ennemi` |
| `butin` | Génération de butin par lieu | `Loot_Generator/publish/linux/butin` |
| `pnj` | Génération de personnages non joueurs | `NPC_Generator/publish/linux/pnj` |

Chaque commande affiche son aide avec `--help` (ou `--aide` quand disponible).
Les dossiers de projet et leurs fichiers de données restent à leur emplacement
actuel; seuls les noms des exécutables publiés sont raccourcis.

Pour reconstruire toutes les versions Linux, macOS et Windows, exécutez le
`publish.sh` de chaque dossier de projet.
