using System.Text.Json;

namespace Enemy_Generator;

class UI
{
    public static void Display_Help()
    {
        Console.WriteLine("Utilisation : ennemi [options]");
        Console.WriteLine("Options :");
        Console.WriteLine("  --verbose                          : Afficher les informations détaillées");
        Console.WriteLine("  --validate-database [dossier]      : Charger et vérifier chaque fichier JSON d'ennemi");
        Console.WriteLine("  -n [nom]                            : Choisir un ennemi par son nom");
        Console.WriteLine("  -r [type]                           : Choisir un ennemi au hasard");
        Console.WriteLine("  -c / --count [nombre]               : Générer plusieurs ennemis (différents par défaut)");
        Console.WriteLine("  --same                              : Répéter le même ennemi avec -r et --count");
        Console.WriteLine("  Les humanoïdes « Any Race » reçoivent des détails et armes générés en français");
        Console.WriteLine("  -s / --search [texte]               : Chercher par nom, type, catégorie ou utiliser 'all'");
        Console.WriteLine("  Les filtres de caractéristiques peuvent être combinés; ils doivent tous correspondre :");
        Console.WriteLine("    --ac / --armor-class [valeur]     : Filtrer la classe d'armure (ex. --ac >=15)");
        Console.WriteLine("    --hp / --hit-points [valeur]      : Filtrer les points de vie (ex. --hp <50)");
        Console.WriteLine("    --walk / --speed-walk [valeur]    : Filtrer la vitesse de marche (ex. --walk >=30)");
        Console.WriteLine("    --cr / --challenge [valeur]       : Filtrer le facteur de puissance (ex. --cr <=2.5)");
        Console.WriteLine("    --skill [texte]                   : Chercher une compétence ou sa valeur");
        Console.WriteLine("    --sense [texte]                   : Chercher un sens ou sa portée");
        Console.WriteLine("    --language [texte]                : Chercher une langue");
        Console.WriteLine("    --source [texte]                  : Chercher une source");
        Console.WriteLine("    --multiattack [texte]             : Chercher une attaque multiple");
        Console.WriteLine("    --attack [texte]                  : Chercher une attaque ou ses détails");
        Console.WriteLine("    --action [texte]                  : Chercher une action ou ses détails");
        Console.WriteLine("    --ability [texte]                 : Chercher une capacité ou ses détails");
        Console.WriteLine("  -e / --export <chemin>              : Exporter en .txt, .json ou .pdf");
        Console.WriteLine("                                       : Par défaut : exports/{Nom de l'ennemi}.txt");
        Console.WriteLine("  --imperial / --us-units             : Utiliser les pieds, pouces et miles");
        Console.WriteLine("  -in / --import <fichier.json>       : Importer une fiche JSON ou un export de l'application");
        Console.WriteLine("  --set chemin=valeur                 : Modifier une valeur importée (ex. baseValues.hitDice=4d10)");
        Console.WriteLine("                                       : Champs disponibles : points de vie, CA, vitesse, caractéristiques");
        Console.WriteLine("  --add-ability <nom>                 : Ajouter une capacité avec --ability-description <texte>");
        Console.WriteLine("  Les modifications importées restent en mémoire; utilisez -e pour les enregistrer.");
        Console.WriteLine("  -h / --help                         : Afficher cette aide");
    }

    public static void Display_Manual()
    {
        Console.WriteLine("""
        GÉNÉRATEUR D'ENNEMIS - MANUEL RAPIDE

        Depuis le dossier du projet :
          dotnet run -- [options]

        Ou utilisez l'exécutable publié :
          ./publish/linux/ennemi [options]

        CHOISIR UN ENNEMI
          dotnet run -- -n "Ape"
            Chercher un ennemi par nom. Placez les noms avec espaces entre guillemets.

          dotnet run -- -r
            Choisir un ennemi au hasard.

          dotnet run -- -r "Dragon"
            Choisir au hasard un ennemi d'un type ou d'une catégorie.

          dotnet run -- -r --count 4
            Générer quatre ennemis aléatoires différents. La sélection multiple
            évite les doublons par défaut.

          dotnet run -- -r "Dragon" --count 4 --same
            Générer quatre exemplaires d'un dragon choisi au hasard.

          dotnet run -- -n "Ape" --count 3
            Générer trois exemplaires de l'ennemi choisi.

          Les humanoïdes « Any Race » reçoivent automatiquement un nom, une race,
          une classe, une apparence, une personnalité, une motivation et des armes.

          dotnet run -- path/to/enemy.json
            Charger le fichier JSON d'un ennemi précis.

        CHERCHER DANS LA BASE
          dotnet run -- --search dragon
            Chercher dans les noms, types, catégories et chemins des fiches.

          dotnet run -- --ac '>=15' --hp '<=100' --cr '<=2.5'
            Filtrer par caractéristiques avec <, <=, =, >= et >.
            Les filtres se combinent : chaque condition doit correspondre.

          dotnet run -- --search dragon --walk '>=30' --language Common
            Combiner une recherche générale avec des filtres de caractéristiques.

          Filtres textuels : --skill, --sense, --language, --source,
          --multiattack, --attack, --action, and --ability.
          La casse est ignorée et une partie de la valeur peut correspondre.
          La vitesse de marche est exprimée selon l'unité de la base.

        IMPORTER, MODIFIER ET EXPORTER
          dotnet run -- --import enemy.json
            Importer une fiche de la base ou un export JSON de l'application.
            La fiche s'affiche dans la console.

          dotnet run -- --import enemy.json --set baseValues.hitDice=4d10
            Modifier une valeur en mémoire. Autres exemples :
              --set baseValues.hitPoints=55
              --set baseValues.armorClass=16
              --set baseValues.speed.walk=40
              --set baseValues.strength=18

          dotnet run -- --import enemy.json \
            --add-ability "Stone Skin" \
            --ability-description "The creature resists physical damage."
            Ajouter une capacité. Les deux options sont obligatoires.

          dotnet run -- --import enemy.json \
            --set baseValues.hitDice=4d10 \
            --add-ability "Stone Skin" \
            --ability-description "The creature resists physical damage." \
            --export exports/stone-enemy.json
            Exporter les données modifiées en .json, .txt ou .pdf.

          dotnet run -- -n "Ape" -e exports/ape.pdf
            Exporter un ennemi. Formats possibles : .json, .txt ou .pdf.
            Sans chemin après -e, le fichier par défaut est exports/{Nom}.txt.

        UNITÉS
          Les distances sont affichées en métrique par défaut.
          Ajoutez --imperial (ou --us-units) pour afficher pieds et miles.

        AUTRE
          dotnet run -- --validate-database
            Vérifier chaque fichier JSON de la base.

          dotnet run -- --help
            Afficher la liste courte des options.
        """);
    }
}