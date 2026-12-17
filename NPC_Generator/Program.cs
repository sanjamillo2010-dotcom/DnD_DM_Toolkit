using System.Collections;

namespace NPC_Generator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Get_Arguments(args);
            if (Options.needs_help == false)
            {
                if (Options.is_inport == true)
                {
                    Inport.Inport_json();
                }

                Generate_NPC();
                UI.Display_NPC_Info();
                if (Options.is_export == true)
                {
                    try
                    {
                        Export.Export_NPC_Info();
                    }
                    catch (Exception exception) when (
                        exception is IOException or
                        UnauthorizedAccessException or
                        ArgumentException or
                        System.Text.Json.JsonException or
                        InvalidOperationException)
                    {
                            Console.Error.WriteLine($"Erreur : impossible d'exporter le PNJ : {exception.Message}");
                    }
                }
            }
        }
        static void Get_Arguments(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--verbose")
                {
                    Options.Verbose = true;
                        Console.WriteLine("Mode détaillé activé.");
                }
            }
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--verbose" : break;
                    case "-h":
                    case "--help":
                        Options.needs_help = true;
                        UI.Display_Help();
                        break;
                    case "--name":
                        if (i + 1 < args.Length)
                        {
                            NPC_Options.is_name_random = false;
                            NPC_Options.name = args[i + 1];
                            if (Options.Verbose == true)
                            {
                                    Console.WriteLine("Debug : nom : " + NPC_Options.name + " | aléatoire : " + NPC_Options.is_name_random);
                            }
                            i++; 
                        }
                        else
                        {
                                Console.WriteLine("Erreur : l'option --name exige une valeur.");
                        }
                        break;
                    case "--race":
                        if (i + 1 < args.Length)
                        {
                            NPC_Options.is_race_random = false;
                            NPC_Options.race = args[i + 1];
                            if (Options.Verbose == true)
                            {
                                    Console.WriteLine("Debug : race : " + NPC_Options.race + " | aléatoire : " + NPC_Options.is_race_random);
                            }
                            i++; 
                        }
                        else
                        {
                                Console.WriteLine("Erreur : l'option --race exige une valeur.");
                        }
                        break;
                    case "--class":
                        if (i + 1 < args.Length)
                        {
                            NPC_Options.is_classe_random = false;
                            NPC_Options.classe = args[i + 1];
                            if (Options.Verbose == true)
                            {
                                    Console.WriteLine("Debug : classe : " + NPC_Options.classe + " | aléatoire : " + NPC_Options.is_classe_random);
                            }
                            i++;
                        }
                        else
                        {
                                Console.WriteLine("Erreur : l'option --class exige une valeur.");
                        }
                        break;
                    case "-a":
                    case "--apparence":
                        NPC_Options.is_apparence_random = false;
                            Console.WriteLine("Saisissez l'apparence : ");
                        NPC_Options.apparence = Console.ReadLine() ?? string.Empty;
                        if (Options.Verbose == true)
                        {
                                Console.WriteLine("Debug : apparence : " + NPC_Options.apparence + " | aléatoire : " + NPC_Options.is_apparence_random);
                        }
                        break;
                    case "-p":
                    case "--perssonnality":
                        NPC_Options.is_perssonnality_random = false;
                            Console.WriteLine("Saisissez la personnalité : ");
                        NPC_Options.perssonnality = Console.ReadLine() ?? string.Empty;
                        if (Options.Verbose == true)
                        {
                                Console.WriteLine("Debug : personnalité : " + NPC_Options.perssonnality + " | aléatoire : " + NPC_Options.is_perssonnality_random);
                        }
                        break;
                    case "-m":
                    case "--motivtion":
                        NPC_Options.is_motivtion_random = false;
                            Console.WriteLine("Saisissez la motivation : ");
                        NPC_Options.motivtion = Console.ReadLine() ?? string.Empty;
                        if (Options.Verbose == true)
                        {
                                Console.WriteLine("Debug : motivation : " + NPC_Options.motivtion + " | aléatoire : " + NPC_Options.is_motivtion_random);
                        }
                        break;
                    case "-i":
                    case "--intro":
                        NPC_Options.is_intro_random = false;
                            Console.WriteLine("Saisissez l'introduction : ");
                        NPC_Options.intro = Console.ReadLine() ?? string.Empty;
                        if (Options.Verbose == true)
                        {
                                Console.WriteLine("Debug : introduction : " + NPC_Options.intro + " | aléatoire : " + NPC_Options.is_intro_random);
                        }
                        break;
                    case "-e":
                    case "--export":
                        if (i + 1 < args.Length &&
                            (args[i + 1].EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
                             args[i + 1].EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
                             args[i + 1].EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)))
                        {
                            Options.export_file_path = args[i + 1];
                            Options.is_export = true;
                            if (Options.Verbose == true)
                            {
                                    Console.WriteLine("Debug : chemin d'export : " + Options.export_file_path);
                            }
                            i++; 

                            try
                            {
                                var fullPath = Path.GetFullPath(Options.export_file_path);
                                var directory = Path.GetDirectoryName(fullPath);

                                if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                                {
                                        Console.WriteLine($"Erreur : le dossier de « {Options.export_file_path} » n'existe pas.");
                                    Options.needs_help = true;
                                    return;
                                }
                            }
                            catch (ArgumentException)
                            {
                                    Console.WriteLine("Erreur : le chemin du fichier est invalide.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (NotSupportedException)
                            {
                                    Console.WriteLine("Erreur : le format du chemin n'est pas pris en charge.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (PathTooLongException)
                            {
                                    Console.WriteLine("Erreur : le chemin du fichier est trop long.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (UnauthorizedAccessException)
                            {
                                    Console.WriteLine("Erreur : vous n'avez pas la permission d'écrire à cet emplacement.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (IOException ex)
                            {
                                    Console.WriteLine($"Erreur : impossible d'écrire le fichier : {ex.Message}");
                                Options.needs_help = true;
                                return;
                            }
                        }
                        else
                        {
                                Console.WriteLine("Erreur : --export exige un chemin se terminant par .json, .txt ou .pdf.");
                            Options.needs_help = true;
                        }
                        break;
                    case "-in":
                    case "--inport":
                        if (i + 1 < args.Length && args[i + 1].EndsWith(".json"))
                        {
                            Options.inport_file_path = args[i + 1];
                            Options.is_inport = true;
                            if (Options.Verbose == true)
                            {
                                    Console.WriteLine("Debug : chemin d'import : " + Options.inport_file_path);
                            }
                            i++; 

                            try
                            {
                                var fullPath = Path.GetFullPath(Options.inport_file_path);
                                var directory = Path.GetDirectoryName(fullPath);

                                if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                                {
                                        Console.WriteLine($"Erreur : le dossier de « {Options.inport_file_path} » n'existe pas.");
                                    Options.needs_help = true;
                                    return;
                                }
                            }
                            catch (ArgumentException)
                            {
                                    Console.WriteLine("Erreur : le chemin du fichier est invalide.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (NotSupportedException)
                            {
                                    Console.WriteLine("Erreur : le format du chemin n'est pas pris en charge.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (PathTooLongException)
                            {
                                    Console.WriteLine("Erreur : le chemin du fichier est trop long.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (UnauthorizedAccessException)
                            {
                                    Console.WriteLine("Erreur : vous n'avez pas la permission d'écrire à cet emplacement.");
                                Options.needs_help = true;
                                return;
                            }
                            catch (IOException ex)
                            {
                                    Console.WriteLine($"Erreur : impossible de lire le fichier : {ex.Message}");
                                Options.needs_help = true;
                                return;
                            }
                        }
                        else
                        {
                                Console.WriteLine("Erreur : --inport exige un chemin de fichier se terminant par .json.");
                            Options.needs_help = true;
                        }
                        break;
                    default:
                            Console.WriteLine($"Option inconnue : {args[i]}");
                        UI.Display_Help();
                        Options.needs_help = true;
                        break;
                }
            }
        }
        static void Generate_NPC()
        {
            if (NPC_Options.is_race_random == true)
            {
                NPC_Options.Get_rand_race();
            }
            if (NPC_Options.is_name_random == true)
            {
                NPC_Options.Get_rand_name();
            }
            if (NPC_Options.is_classe_random == true)
            {
                NPC_Options.Get_rand_classe();
            }
            if (NPC_Options.is_apparence_random == true)
            {
                NPC_Options.Get_rand_apparence();
            }
            if (NPC_Options.is_perssonnality_random == true)
            {
                NPC_Options.Get_rand_perssonnality();
            }
            if (NPC_Options.is_motivtion_random == true)
            {
                NPC_Options.Get_rand_motivtion();
            }
            if (NPC_Options.is_intro_random == true)
            {
                NPC_Options.Get_rand_intro();
            }
        }
    }
}