using NPC_Generator;

namespace CR_Calculator;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Get_args(args);
            if (Options.need_help)
            {
                UI.Display_Help();
                return;
            }

            Calculator.Get_Party_XP_Buget();
            var report = Calculator.Generate_Encounter_Report(
                Options.XP_Budgets,
                Options.Max_monsters);

            Console.WriteLine("Budget d'XP : " + Options.XP_Budgets);
            Display_Encounter_Suggestions(report);

            if (Options.Json_report_path is not null)
            {
                Calculator.Write_Encounter_Report(Options.Json_report_path, report);
                Console.WriteLine("Rapport JSON enregistré ici : " + Options.Json_report_path);
            }
        }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine("Erreur : " + exception.Message);
            Environment.ExitCode = 1;
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine("Impossible d'écrire le rapport JSON : " + exception.Message);
            Environment.ExitCode = 1;
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.Error.WriteLine("Impossible d'écrire le rapport JSON : " + exception.Message);
            Environment.ExitCode = 1;
        }
    }

    static void Display_Encounter_Suggestions(EncounterReport report)
    {
        Console.WriteLine();
        Console.WriteLine($"PROPOSITIONS DE RENCONTRE  |  Budget : {report.XpBudget:N0} XP  |  Limite de créatures : {report.MaxMonsters}");
        Console.WriteLine(new string('-', 76));

        if (report.Suggestions.Count == 0)
        {
            Console.WriteLine("Aucune proposition de rencontre ne respecte ce budget.");
            return;
        }

        for (int i = 0; i < report.Suggestions.Count; i++)
        {
            var suggestion = report.Suggestions[i];
            Console.WriteLine(
                $"Rencontre {i + 1}  |  {suggestion.TotalXp:N0} / {report.XpBudget:N0} XP  |  " +
                $"{suggestion.RemainingXp:N0} XP sous le budget  |  {suggestion.CreatureCount} créature(s)");
            Console.WriteLine("  Qté   FP       XP chacune   XP total");

            foreach (var creature in suggestion.Creatures)
            {
                int creatureTotalXp = creature.XpEach * creature.Quantity;
                Console.WriteLine(
                    $"  {creature.Quantity,3}   {creature.ChallengeRating,-5}  " +
                    $"{creature.XpEach,10:N0}  {creatureTotalXp,12:N0}");
            }

            Console.WriteLine(new string('-', 76));
        }
    }

    static void Get_args(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--verbose":
                    Options.is_verbose = true;
                    break;
                case "-h":
                case "--help":
                    Options.need_help = true;
                    break;
                case "-n":
                    Options.Num_of_PC = Read_Int_Argument(args, ref i);
                    break;
                case "-l":
                    Options.PC_level = Read_Int_Argument(args, ref i);
                    break;
                case "-d":
                    Options.Difficulty = Read_Int_Argument(args, ref i);
                    break;
                case "--max-monsters":
                    Options.Max_monsters = Read_Int_Argument(args, ref i);
                    break;
                case "--json":
                    Options.Json_report_path = Read_String_Argument(args, ref i);
                    break;
                default:
                    throw new ArgumentException($"Option inconnue : {args[i]}");
            }
        }
    }

    static int Read_Int_Argument(string[] args, ref int index)
    {
        string value = Read_String_Argument(args, ref index);
        if (!int.TryParse(value, out int result))
        {
            throw new ArgumentException($"Un nombre entier est attendu après {args[index - 1]}.");
        }

        return result;
    }

    static string Read_String_Argument(string[] args, ref int index)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith('-'))
        {
            throw new ArgumentException($"Valeur manquante après {args[index]}.");
        }

        return args[++index];
    }
}
