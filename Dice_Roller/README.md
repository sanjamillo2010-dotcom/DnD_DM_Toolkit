
# Lanceur de dés (`DiceRoller`)

A command-line dice roller built with .NET 10. It supports configurable dice rolls and D&D-style ability-score generation.

## Requirements

- .NET 10 SDK

## Quick Start

Build the project:

```sh
dotnet build
```

Run the app with options after `--`:

```sh
dotnet run -- [options]
```

With no options, the app rolls one d20:

```sh
dotnet run
```

## Options

| Option | Description |
| --- | --- |
| `-d N`, `--dice N` | Set the number of sides on each die. `N` must be a positive integer. Default: `20`. |
| `-x N`, `--num_of_dice N` | Set how many dice to roll in one roll. `N` must be a positive integer. Default: `1`. |
| `-m N`, `--mod N` | Add the integer `N` to the result. Negative values are allowed. Default: `0`. |
| `-t N`, `--times N` | Repeat the selected roll mode `N` times. `N` must be a positive integer. Default: `1`. |
| `-c`, `--carac` | Generate six ability scores using the 4d6-drop-lowest method. |
| `--verbose` | Show individual die rolls and other debug details. |
| `-h`, `--help` | Show the help text and exit. |

Options can be combined. For example, roll two d10s, subtract 1, and repeat the roll three times:

```sh
dotnet run -- -d 10 -x 2 -m -1 -t 3
```

Output

```sh
Bienvenue dans le lanceur de dés du kit MJ D&D
Résultat : 8 + -1 = 7
Résultat : 5 + -1 = 4
Résultat : 14 + -1 = 13
```

## Ability-Score Mode

Use `-c` to generate six scores. Each score is made by rolling four six-sided dice and adding the highest three. The scores are then displayed from highest to lowest, with the ability modifier for each score.

The ability modifier is calculated as:

```text
floor((score - 10) / 2)
```

For example, a score of `15` gives a `+2` modifier, while a score of `9` gives a `-1` modifier. The app does not assign the scores to Strength, Dexterity, Constitution, Intelligence, Wisdom, or Charisma; choose those assignments yourself.

The `-m` option is applied to each generated score in this mode. It is a custom adjustment, not part of the standard 4d6-drop-lowest method. The `-d` and `-x` options do not change the ability-score dice method.

Generate ability scores three times and show the dice used:

```sh
dotnet run -- -c
```

output

```sh
Bienvenue dans le lanceur de dés du kit MJ D&D
Caractéristique 1 : 16 (modificateur : +3)
Caractéristique 2 : 14 (modificateur : +2)
Caractéristique 3 : 14 (modificateur : +2)
Caractéristique 4 : 11 (modificateur : +0)
Caractéristique 5 : 8 (modificateur : -1)
Caractéristique 6 : 8 (modificateur : -1)
```

## Publish

Create self-contained Linux x64, macOS ARM64, and Windows x64 builds with:

```sh
./publish.sh
```

The outputs are written to `publish/linux/`, `publish/macos/`, and
`publish/windows/`.

L'exécutable publié s'appelle `DiceRoller` (ou `DiceRoller.exe` sous Windows).
