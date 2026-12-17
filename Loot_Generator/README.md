# Générateur de butin (`LootGenerator`)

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
dotnet run -- --help
```

Generate items themed for the place where the party found them:

```bash
dotnet run -- --lieu forêt --nombre 5
dotnet run -- --lieu arctique --nombre 6 --seed 42 --export exports/butin-arctique.json
```

Les lieux pris en charge sont la forêt, la montagne, la grotte, le désert, le
marais, l'Arctique, la côte, la ville, le donjon et les ruines. Utilisez
`--liste-lieux` pour afficher la liste. Une graine reproduit le résultat;
les exports acceptent `.txt` et `.json`.

Les données des ennemis ne précisent pas leur habitat. Le lieu est donc choisi
explicitement au lieu d'être deviné à partir du type de créature. Les tables
sont chargées depuis `conf/loot-tables.json`. Ajoutez ou modifiez les lieux avec
la structure suivante :

```json
{
  "locations": [
    {
      "id": "forest",
      "name": "Forest",
      "aliases": ["woodland"],
      "items": [
        {
          "name": "Moss-covered silver locket",
          "description": "A pressed fern is sealed beneath its cloudy glass.",
          "value": "8 gp"
        }
      ]
    }
  ]
}
```

## Publish

The PublishProfiles/ directory is included in this project,
so publishing works after cloning this repository.

```bash
./publish.sh
```

The publishing profiles and helper script are located in
the PublishProfiles/ directory.
