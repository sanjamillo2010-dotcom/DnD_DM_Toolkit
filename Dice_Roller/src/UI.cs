namespace Dice_Roller;

public class UI
{
    public static void PrintHelp()
    {
        Console.WriteLine("Aide :");
        Console.WriteLine("des -d [nombre] [options]");
        Console.WriteLine("-d / --dice [nombre]     : nombre de faces du dé");
        Console.WriteLine("-m / --mod [nombre]      : modificateur à ajouter au résultat");
        Console.WriteLine("-x / --num_of_dice [n]   : nombre de dés à lancer");
        Console.WriteLine("-t / --times [nombre]    : nombre de séries de lancers");
        Console.WriteLine("-h / --help              : afficher l'aide");
        Console.WriteLine("--verbose                : afficher les détails des lancers");
        Console.WriteLine("-c / --carac             : générer six caractéristiques (4d6, retirer le plus faible)");
        Console.WriteLine("sans option              : lancer un d20");
    }
}