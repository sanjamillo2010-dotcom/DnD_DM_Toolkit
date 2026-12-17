namespace NPC_Generator;

class UI
{
    public static void Display_Help()
    {
        Console.WriteLine("Utilisation : cr [options]");
        Console.WriteLine("Options :");
        Console.WriteLine("  -n <nombre>            : Nombre de personnages (défaut : 1)");
        Console.WriteLine("  -l <niveau>            : Niveau du groupe (1 à 20, défaut : 1)");
        Console.WriteLine("  -d <difficulté>        : Difficulté : 1 = facile, 2 = moyenne, 3 = difficile, 4 = mortelle");
        Console.WriteLine("  --max-monsters <nombre>: Nombre maximal de créatures par proposition (défaut : 4)");
        Console.WriteLine("  --json <chemin>        : Enregistrer le rapport de rencontre au format JSON");
        Console.WriteLine("  --verbose              : Afficher les informations détaillées");
        Console.WriteLine("  -h, --help             : Afficher cette aide");
    }

}