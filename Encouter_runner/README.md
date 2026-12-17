# Suivi de rencontre (`EncounterRunner`)

A compact, argument-driven D&D 5e encounter planner and initiative/HP tracker. It reads
enemy records from `conf/Enemy_Database/enemies/` and can load additional records from
JSON files produced by the Enemy Generator.

## Requirements

- .NET 10 SDK

## Build and run

```bash
dotnet build
dotnet run -- --help
```

For example, start a combat with three goblins against four level-3 characters:

```bash
dotnet run -- --players 4 --level 3 --enemy "goblin:3"
```

Player initiative is entered interactively; enemy initiative is rolled automatically.
During combat, use short commands such as `d Goblin 5`, `h Player 1 3`,
`i Player 2`, or `k Goblin 1`. A shortened target name works if it matches only
one combatant; use the full displayed name if it is ambiguous. Use `;` for multiple
actions, or add `end` after an action to finish the turn (for example `d Goblin 5 end`).
The full command names `damage`, `heal`, `incapa`, and `kill` also work.
Enemy HP, AC, abilities, and attack names are displayed at setup; `--verbose` also
prints ability and attack descriptions. Player HP tracking is optional:

```bash
dotnet run -- --players 2 --levels 2,3 --player-name "Ari,Bryn" --player-hp 18,24 --enemy wolf
```

## Planning and enemy data

Calculate the XP thresholds and create a suggested encounter without entering combat:

```bash
dotnet run -- --players 4 --level 3 --difficulty hard --plan --verbose
```

The thresholds use the D&D 5e (2014) party-level table and the standard monster-count
adjustment. You can also choose enemies interactively by omitting `--enemy`. Enemy names
and IDs are matched case-insensitively. Add custom or generated JSON records with:

```bash
dotnet run -- --players 4 --level 3 --enemy-json ./generated-enemies.json
```

When choosing enemies interactively, select random enemies, random enemies by creature
type, or search and choose by name. Random selection asks for a terrain, enemy count,
and whether to repeat one enemy. Terrain matching is a best-effort name/type/subtype
heuristic because the enemy data does not provide structured habitat fields. After
selection, the calculator reports the encounter's base XP, adjusted XP, and estimated
difficulty for the party. Random picks are distinct by default. To choose randomly from
the command line, use:

```bash
dotnet run -- --players 4 --level 3 -r Beast -c 3
dotnet run -- --players 4 --level 3 --random Undead --count 4 --same
```

`-r` / `--random` accepts an optional type, subtype, or database category (for example
`Beast`, `Goblinoid`, or `beasts`). Without a type it selects from all enemies. `--same`
repeats one random pick; otherwise `--count` chooses different enemy records.

Random selections can be limited by subtype, category, and challenge rating:

```bash
dotnet run -- --players 4 --level 3 --random Undead --subtype Demon --cr-min 1 --cr-max 5 --count 3
```

The JSON can be one enemy object or an array of enemy objects using the database shape;
each enemy needs `name`, `baseValues.hitPoints`, and `baseValues.armorClass`. Override
the database location with `--database <directory>`.

## CLI options

Run `dotnet run -- --help` for the short help or `dotnet run -- --man` for the full
combat command reference. `--verbose` prints the database location and XP thresholds.
Use `--list-enemies` to print the local database and exit.

## Rules scope

Encounter XP thresholds and monster-count adjustments follow the 2014 5e encounter
building rules. An adjusted XP value below the Easy threshold is reported as Trivial.
These thresholds estimate encounter difficulty; they do not guarantee an outcome.
Combat is a lightweight tracker, not a full rules engine: it does not automate actions,
conditions, movement, saving throws, death saves, rests, or tie-breaking for initiative.

## Publish

```bash
./publish.sh
```
