# Générateur de PNJ (`NPCGenerator`)

A command-line tool that creates a Dungeons & Dragons NPC with a randomly
selected name, race, class, appearance, personality, motivation, and introduction.
You can also provide some details yourself and let the program generate the rest.

## Requirements

- Bash and the .NET SDK to build and publish.
- The generated Linux/Win/MacOs executable is self-contained; a .NET runtime is not
  required to run it.

## Build and run

From the repository/project directory, run the publish script to build and
publish the Linux, macOS, and Windows versions:

```bash
./publish.sh
```

The Linux executable is created at `publish/linux/NPCGenerator`; it is not
placed in the repository root. From the repository directory, launch it with:

```bash
./publish/linux/NPCGenerator --help
```

The published executable needs the adjacent `conf/` directory, which contains
the NPC option data. Keep that directory beside the executable when moving or
distributing the build.

For development, run the project directly with the .NET SDK:

```bash
dotnet run -- --help
```

## Publish for supported platforms

The script publishes self-contained, single-file builds for:

- Linux x64: `publish/linux/`
- macOS ARM64 (Apple Silicon): `publish/macos/`
- Windows x64: `publish/windows/`

On macOS, run the executable from `publish/macos/` with `./NPCGenerator`. On
Windows, run `NPCGenerator.exe` from `publish/windows/`.

## Commands

Pass options to the published executable. The examples below assume the current
directory is `publish/linux/`:

| Option | Description |
| --- | --- |
| `--name <name>` | Use the supplied name instead of choosing one randomly. |
| `--race <race>` | Use the supplied race instead of choosing one randomly. |
| `--class <class>` | Use the supplied class instead of choosing one randomly. |
| `-a`, `--apparence` | Enter an appearance when prompted. |
| `-p`, `--perssonnality` | Enter a personality when prompted. |
| `-m`, `--motivtion` | Enter a motivation when prompted. |
| `-i`, `--intro` | Enter an introduction when prompted. |
| `-in`, `--inport <file.json>` | Load an NPC from a JSON file before generating or displaying the result. |
| `-e`, `--export <file>` | Export the generated NPC to a `.json`, `.txt`, or `.pdf` file. |
| `--verbose` | Print additional option/debug information. |
| `-h`, `--help` | Display help. |

Fields not specified on the command line are generated randomly. If a JSON file is
imported, values from that file are used only for fields that are still random;
explicit command-line arguments always override imported values. For example:

```bash
./NPCGenerator
./NPCGenerator --name "Mira Thorn" --race Humain
./NPCGenerator --class "Barde du savoir" --verbose
./NPCGenerator --apparence
./NPCGenerator -in ../../exports/test.json
./NPCGenerator -in ../../exports/test.json --name Bob
```

Quote values that contain spaces so the shell passes each value as one argument.
The appearance, personality, motivation, and introduction options prompt for
text in the terminal.
NPC headings, field labels, and help options are colored when the program writes
directly to an interactive terminal. Colors are automatically omitted when
output is redirected or piped.
PDF exports contain the NPC details and configured theme colors; no portrait
image is generated or embedded.

## NPC option data

The `conf/` directory contains the random option lists:

- `names.json` — names
- `race.json` — races and their selection probabilities
- `race_profiles.json` — race-specific names, appearances, and personalities
- `class.json` — classes and specializations
- `apparence.json` — appearances
- `perssonnality.json` — personality descriptions
- `motivtion.json` — motivations
- `intro.json` — introductions

Race entries have a name and a probability weight, for example:

```json
{ "name": "Humain", "probability": 28 }
```

Race probabilities are integer percentages. They must all be positive and add
up to `100`. Increasing a race's probability makes it more likely to be selected.
The generator includes 14 races. Its race profiles provide distinct names,
appearance details, and personality hooks; races without a profile use the
general name, appearance, and personality lists.
Expanded shared option lists add more names, appearances, personalities,
motivations, introductions, and class specializations. Each race profile also
provides additional race-specific names, appearances, and personality choices.

## PDF theme

Edit `conf/theme.json` to configure the PDF background, border, and text colors.
Each value must be an `#RRGGBB` color.

## Troubleshooting

- If the program reports that a JSON file cannot be found, make sure the
  `conf/` directory is beside the executable and contains the JSON configuration files.
- If race selection fails because of invalid data, check that every race entry
  has a non-empty `name`, a positive `probability`, and that the probabilities
  total `100`.
- If `./NPCGenerator` reports “No such file or directory” from the repository
  root, use `./publish/linux/NPCGenerator` after publishing, or `dotnet run --`
  while developing. The executable is not created in the repository root.
- Run `./publish.sh` from the repository/project directory so it can find
  `NPC_Generator.csproj`.
