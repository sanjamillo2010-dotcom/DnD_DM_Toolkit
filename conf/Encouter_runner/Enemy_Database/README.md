# Enemy_Database

Base de données d'ennemis **D&D 5e (édition 2014)** pour l'application CLI `Enemy_Generator`.
Un fichier JSON par ennemi, rangé par catégorie de créature, dans `conf/Enemy_Database/enemies/`.

## Ajouter des ennemis personnalisés

Il n'y a pas de limite fixe au nombre d'ennemis. Ajoutez un fichier JSON par ennemi dans
`enemies/` ou dans un sous-dossier de catégorie existant ou nouveau. L'application recherche
récursivement tous les sous-dossiers. Utilisez un fichier existant comme modèle, conservez sa
structure JSON et donnez au nouveau fichier l'extension `.json`.

Validez ensuite toute la base de données depuis le dossier du projet :

```bash
dotnet run -- --validate-database
```

Avec une version publiée, ajoutez les fichiers dans `conf/Enemy_Database/enemies/` à côté de
l'exécutable, puis lancez `--validate-database`. Aucun rebuild ni nouvelle publication n'est
nécessaire.

## Contenu

- **Nombre total d'ennemis : 334**
- Édition : **D&D 5e 2014** exclusivement (aucune statistique de l'édition 2024 n'est mélangée).

| Catégorie | Dossier | Ennemis |
|---|---|---|
| Aberrations | `enemies/aberrations/` | 5 |
| Beasts (bêtes) | `enemies/beasts/` | 97 |
| Celestials | `enemies/celestials/` | 6 |
| Constructs | `enemies/constructs/` | 9 |
| Dragons | `enemies/dragons/` | 43 |
| Elementals | `enemies/elementals/` | 16 |
| Fey | `enemies/fey/` | 6 |
| Fiends | `enemies/fiends/` | 23 |
| Giants | `enemies/giants/` | 10 |
| Humanoids | `enemies/humanoids/` | 50 |
| Monstrosities | `enemies/monstrosities/` | 39 |
| Oozes | `enemies/oozes/` | 4 |
| Plants | `enemies/plants/` | 6 |
| Undead | `enemies/undead/` | 20 |

Répartition par Challenge Rating : CR 0 (29), CR 1/8 (19), CR 1/4 (32), CR 1/2 (33), CR 1 (25), CR 2 (43), CR 3 (22), CR 4 (15), CR 5 (27), CR 6 (10), CR 7 (6), CR 8 (10), CR 9 (8), CR 10 (6), CR 11 (7), CR 12 (2), CR 13 (8), CR 14 (3), CR 15 (4), CR 16 (5), CR 17 (4), CR 19 (1), CR 20 (3), CR 21 (4), CR 22 (2), CR 23 (3), CR 24 (2), CR 30 (1).

## Sources et droits d'utilisation

Les données proviennent du **System Reference Document 5.1 (SRD 5.1)** de Wizards of the Coast, via le jeu de données ouvert
[5e-bits/5e-database](https://github.com/5e-bits/5e-database) (`src/2014/en/5e-SRD-Monsters.json`), converti par script vers le format ci-dessous.

> This work includes material taken from the System Reference Document 5.1 ("SRD 5.1") by Wizards of the Coast LLC
> and available at https://dnd.wizards.com/resources/systems-reference-document.
> The SRD 5.1 is licensed under the Creative Commons Attribution 4.0 International License
> available at https://creativecommons.org/licenses/by/4.0/legalcode.

Cette attribution doit être conservée si vous redistribuez la base. Aucun contenu issu de livres non libres (Monster Manual, Volo, Mordenkainen, etc.) n'a été ajouté.

## Format des fichiers

Tous les fichiers ont exactement les mêmes clés, dans le même ordre, avec les mêmes types. Seules les **Base Values** sont fournies
(`baseValues`) : `rootValues` et `finalValues` sont à créer en mémoire par l'application.

Clés principales : `id`, `name`, `source`, `type`, `subtype`, `size`, `alignment`, `challengeRating` (nombre décimal),
`experiencePoints`, `proficiencyBonus`, `baseValues`, `savingThrows`, `skills`, `damageVulnerabilities`, `damageResistances`,
`damageImmunities`, `conditionImmunities`, `senses`, `languages`, `attacks`, `abilities`, `reactions`, `legendaryActions`, `description`.

Champs ajoutés (compatibles avec la structure commune) :

| Champ | Rôle |
|---|---|
| `baseValues.hitPointsRoll` | Formule complète de PV, ex. `18d10+36` |
| `baseValues.speed.hover` | Booléen (vol stationnaire) |
| `armorClassDetails` | Détail de la CA : type (`natural`, `armor`, `dex`, `spell`, `condition`), valeur, source |
| `senses` | Valeurs entières en pieds, toutes présentes (0 si absent) + `passivePerception`, `blindBeyondRadius`, `notes` |
| `multiattack` | `description` + `sequences` : liste d'alternatives, chacune une liste de `{name, count, countExpression, type}` |
| `attacks` | Attaques avec jet d'attaque : `attackType` (`melee`, `ranged`, `melee_or_ranged`), `attackKind` (`weapon`/`spell`), `attackBonus`, `reach`, `rangeNormal`, `rangeLong`, `damage`, `damageOptions` |
| `actions` | Actions sans jet d'attaque (souffles, présence effrayante, etc.) |
| `abilities[].spellcasting` | Lanceur de sorts (niveau, caractéristique, DD, emplacements, sorts) ou `{}` |
| `legendaryActions[].cost` | Coût en actions légendaires (1 par défaut) |
| `relatedForms` | Identifiants des autres formes (lycanthropes, vampire) |
| `dataQuality` | Origine, champs manquants, notes de correction |

Conventions :
- `damage` = dégâts cumulés ; `damageOptions` = alternatives exclusives (une main / deux mains, foudre ou tonnerre).
- Les dégâts soumis à un jet de sauvegarde portent un `savingThrow` (`ability`, `dc`, `onSuccess`).
- `usage` : `type` (`per day`, `recharge on roll`, `recharge after rest`, `at will`), `times`, `dice`, `minValue`, `restTypes`.
- Les listes ou objets sans donnée sont vides (`[]` / `{}`), jamais `null`.
- Les identifiants sont en `snake_case` et correspondent au nom de fichier ; les formes multiples sont des ennemis distincts
  (`werewolf_wolf`, `vampire_bat`…), car chaque forme possède son propre bloc de statistiques.
- Les nuées d'animaux (*swarm of Tiny beasts*) sont classées en `beasts` avec le sous-type `Swarm`.

## Vérifications effectuées

Sur les 334 fichiers : JSON valide ; identifiants et noms uniques ; clés, ordre et types identiques partout ;
absence de `rootValues` / `finalValues` ; type de créature cohérent avec le dossier ; CR, XP et bonus de maîtrise conformes à la table officielle ;
points de vie cohérents avec la formule de dés de vie ; dés de dégâts présents dans la description de chaque attaque, bonus d'attaque, allonge et portée
cohérents ; chaque élément d'une multiattaque correspond à une attaque, action ou capacité existante ; tous les monstres de la source sont présents.

## Limites et données incomplètes

- **Seuls les monstres du SRD 5.1 sont inclus** (334 blocs de statistiques, formes alternatives comprises). Les monstres emblématiques non libres
  (beholder, mind flayer, etc.) sont absents par choix légal, pas par oubli.
- Le SRD ne contient aucun monstre aux CR 18, 25, 26, 27, 28 et 29 ; le CR 30 est couvert par la Tarrasque.
- **`description` est vide pour tous les ennemis** et listée dans `dataQuality.missingFields` : le jeu de données source contient quelques textes d'ambiance
  qui ne proviennent pas du SRD, ils n'ont donc pas été repris.
- Les noms et textes sont en anglais (noms officiels).
- Le nombre d'actions légendaires par tour n'est pas fourni par la source ; la règle générale est de 3.
- **4 corrections d'XP** : la source indiquait la moitié de la valeur SRD pour `riding_horse`, `dretch`, `deep_gnome_svirfneblin` et `brass_dragon_wyrmling`
  (le CR, lui, était correct). Les valeurs ont été alignées sur la table officielle ; la correction est notée dans `dataQuality.notes` de chaque fichier.
- Les descriptions textuelles des attaques et capacités restent la référence : le découpage structuré (dégâts, DD, usages) a été extrait par script.

## Utilisation en C#

Les fichiers se désérialisent avec `System.Text.Json` en classes (`PropertyNameCaseInsensitive = true` n'est pas nécessaire : les clés sont en camelCase,
utilisez `JsonSerializerDefaults.Web`). `challengeRating` doit être un `double`.
