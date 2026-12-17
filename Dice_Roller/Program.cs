using static System.Random;

namespace Dice_Roller;
class Program
{
    public static readonly Options options = new();

    static void Main(string[] args)
    {
        Console.WriteLine("Bienvenue dans le lanceur de dés du kit MJ D&D");
        Get_arguments(args);
        if (options.is_invalid_command == false && options.needs_help == false) {
            for (int i = 0 ; i < options.times ; i++) {
                if (options.is_Carac_mode == true)
                {
                    Dice.Roll_Carac();
                }
                else
                {
                    Dice.Roll_Dice();
                }
            }
        }   
    }

    private static void Get_arguments(string[] iargs)
    {
        int num_of_mods = 0;
        for (int x = 0; x < iargs.Length; x++)
        {
            if (iargs[x] == "--verbose")
            {
                options.is_Verbose = true;
                Console.WriteLine("Mode détaillé activé");
            }
        }
        for (int i = 0; i < iargs.Length; i++)
        {
            switch (iargs[i])
            {
                case "--verbose": break;
                case "-h":
                case "--help":
                    UI.PrintHelp();
                    options.needs_help = true;
                    return;
                case "-d":
                case "--dice":
                    if (i + 1 >= iargs.Length)
                    {
                        Console.WriteLine("Erreur de configuration : valeur manquante pour -d / --dice");
                        return;
                    }

                    if (!int.TryParse(iargs[i + 1], out int temp_diceValue) || temp_diceValue <= 0)
                    {
                        Console.WriteLine("Erreur de configuration : indiquez un entier positif pour -d / --dice");
                        return;
                    }
                    options.DiceValue = temp_diceValue;
                    options.is_DiceValue_set = true;
                    i++;
                    if (options.is_Verbose == true)
                    {
                        Console.WriteLine("Debug : Set Dice value to " + options.DiceValue);
                    }
                    break;
                case "-m":
                case "--mod":
                    if (i + 1 >= iargs.Length)
                    {
                        Console.WriteLine("Erreur de configuration : valeur manquante pour -m / --mod");
                        return;
                    }

                    if (!int.TryParse(iargs[i + 1], out int temp_mod))
                    {
                        Console.WriteLine("Erreur de configuration : indiquez un entier pour -m / --mod");
                        return;
                    }

                    options.Modifiers = temp_mod;
                    options.is_Modifiers_set = true;
                    num_of_mods++;
                    i++;
                    if (options.is_Verbose == true)
                    {
                        Console.WriteLine("Debug : modificateur = " + options.Modifiers);
                    }

                    break;
                case "-x":
                case "--num_of_dice":
                    if (i + 1 >= iargs.Length)
                    {
                        Console.WriteLine("Erreur de configuration : valeur manquante pour -x / --num_of_dice");
                        return;
                    }

                    if (!int.TryParse(iargs[i + 1], out int temp_num_of_dice) || temp_num_of_dice <= 0)
                    {
                        Console.WriteLine("Erreur de configuration : indiquez un entier positif pour -x / --num_of_dice");
                        return;
                    }

                    options.num_of_dice = temp_num_of_dice;
                    options.is_num_of_dice_set = true;
                    i++;
                    if (options.is_Verbose == true)
                    {
                        Console.WriteLine("Debug : nombre de dés = " + options.num_of_dice);
                    }

                    break;
                case "-c":
                case "--carac":
                    options.is_Carac_mode = true;
                    options.num_of_dice = 1;
                    options.DiceValue = 6;
                    if (options.is_Verbose == true)
                    {
                        Console.WriteLine("Debug : mode caractéristiques activé");
                    }
                    break;
                case "-t":
                case "--times":
                    if (i + 1 >= iargs.Length)
                    {
                        Console.WriteLine("Erreur de configuration : valeur manquante pour -t / --times");
                        return;
                    }

                    if (!int.TryParse(iargs[i + 1], out int temp_times) || temp_times <= 0)
                    {
                        Console.WriteLine("Erreur de configuration : indiquez un entier positif pour -t / --times");
                        return;
                    }

                    options.times = temp_times;
                    options.is_times_set = true;
                    i++;
                    if (options.is_Verbose == true)
                    {
                        Console.WriteLine("Debug : nombre de séries = " + options.times);
                    }

                    break;
                default:
                    Console.WriteLine("Erreur : option non reconnue, ignorée : " + iargs[i]);
                    UI.PrintHelp();
                    options.is_invalid_command = true;
                    break;
            }
        }
    }
}