# Générateur d'ennemis (`EnemyGenerator`)

A DnD DM Toolkit project.

## Requirements

- .NET 10 SDK

## Target Framework

`net10.0`

## Build

```bash
dotnet build
```

## Run

```bash
dotnet run
```

To load every enemy JSON file and report all files that fail, run:

```bash
dotnet run -- --validate-database
```

An alternate enemy database directory can be passed as an argument:

```bash
dotnet run -- --validate-database /path/to/enemies
```

The same check is available through `sh test-database.sh`.

To load one JSON file directly:

```bash
dotnet run -- /path/to/enemy.json
```

## Generate multiple enemies

Use `--count` (or `-c`) with random selection to generate multiple different
enemies. Random selections are distinct by default. Add `--same` to repeat one
randomly selected enemy instead:

```bash
# Four different random enemies
dotnet run -- -r --count 4

# Four copies of one randomly selected dragon
dotnet run -- -r Dragon --count 4 --same

# Three copies of the named enemy
dotnet run -- -n "Ape" --count 3
```

Different random enemies are selected from the database entries matching any
type, search, or stat filters supplied. If fewer distinct enemies match than
the requested count, the app reports an error. When exporting multiple
enemies, it creates a separate numbered file for each one.

## Customize generic humanoids

Humanoids whose database subtype is `Any Race` automatically receive a random
name, race, class, appearance, personality, and motivation. Their weapon
attacks are replaced with configured weapons from `conf/weapons.json`, using
the character's ability scores and proficiency bonus. Weapon choices are
selected to stay near the original attack's average damage when possible, but
different weapon profiles can still change an encounter's balance. This
flavor-generation step does not add racial traits or class features.

The character details are configured in `conf/names.json`, `conf/race.json`,
`conf/class.json`, `conf/apparence.json`, `conf/perssonnality.json`, and
`conf/motivtion.json`. Changes to these files take effect at runtime and are
also included in published output.

## Add custom enemies

There is no fixed enemy limit. Add one JSON file per enemy under
`conf/Enemy_Database/enemies/`; you can use an existing category folder or
create a new subfolder. The app searches all subfolders, so new files are
available without rebuilding or republishing.

Use an existing enemy file such as
`conf/Enemy_Database/enemies/aberrations/aboleth.json` as a template. Keep the
same JSON structure and give each file a `.json` extension. Then validate all
database files:

```bash
dotnet run -- --validate-database
```

After validation, find custom enemies like any other database entry:

```bash
dotnet run -- --search "My Custom Enemy"
```

For a published app, add the files to the `conf/Enemy_Database/enemies/`
directory next to that platform's executable. For example, on Linux this is
`publish/linux/conf/Enemy_Database/enemies/`. Use `--validate-database` and
`--search` with the published executable to validate and find them.

## Publish

The publish script creates self-contained executables for Linux, macOS, and
Windows, and copies the required `conf/` data into each platform's output.
The .NET runtime is included; the .NET SDK is only needed to build the
publish outputs.

```bash
./publish.sh
```

The resulting applications are in `publish/linux/`, `publish/macos/`, and
`publish/windows/`. Keep each executable beside its `conf/` directory.
