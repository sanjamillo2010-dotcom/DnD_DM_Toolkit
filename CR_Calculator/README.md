# Calculateur de FP (`CRCalculator`)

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

## Encounter report

The calculator prints encounter suggestions that fit the party XP budget. Each
suggestion uses no more than 10 creatures by default. Change that limit with
`--max-monsters`, and write a JSON report with `--json`:

```bash
dotnet run -- -n 4 -l 5 -d 3 --max-monsters 8 --json exports/encounter.json
```

The JSON report includes the XP budget and suggestions with each creature's
Challenge Rating, XP value, and quantity. The project currently has no monster
name or stat-block catalog, so suggestions identify creatures by Challenge
Rating and XP only.

## Publish

```bash
./publish.sh
```

The script creates self-contained Linux x64, macOS ARM64, and Windows x64
builds in `publish/linux/`, `publish/macos/`, and `publish/windows/`.
