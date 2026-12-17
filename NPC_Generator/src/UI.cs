namespace NPC_Generator;

class UI
{
    public static void Display_Help()
    {
        WriteColoredLine("Utilisation : pnj [options]", ConsoleColor.Cyan);
        WriteColoredLine("Options :", ConsoleColor.Cyan);
        WriteHelpOption("--verbose", "Afficher les informations détaillées");
        WriteHelpOption("--name <nom>", "Définir le nom du PNJ");
        WriteHelpOption("--race <race>", "Définir la race du PNJ");
        WriteHelpOption("--class <classe>", "Définir la classe du PNJ");
        WriteHelpOption("-a / --apparence", "Saisir l'apparence du PNJ");
        WriteHelpOption("-p / --perssonnality", "Saisir la personnalité du PNJ");
        WriteHelpOption("-m / --motivtion", "Saisir la motivation du PNJ");
        WriteHelpOption("-i / --intro", "Saisir l'introduction du PNJ");
        WriteHelpOption("-e / --export <chemin>", "Exporter le PNJ en .json, .txt ou .pdf");
        WriteHelpOption("-in / --inport <chemin>", "Charger un PNJ depuis un fichier .json");
        WriteHelpOption("-h / --help", "Afficher cette aide");
    }

    public static void Display_NPC_Info()
    {
        WriteColoredLine("Informations sur le PNJ", ConsoleColor.Cyan);
        WriteField("Nom", NPC_Options.name);
        WriteField("Race", NPC_Options.race);
        WriteField("Classe", NPC_Options.classe);
        WriteField("Apparence", NPC_Options.apparence);
        WriteField("Personnalité", NPC_Options.perssonnality);
        WriteField("Motivation", NPC_Options.motivtion);
        WriteField("Introduction", NPC_Options.intro);
    }

    private static void WriteHelpOption(string option, string description)
    {
        WriteColored(option, ConsoleColor.Yellow);
        Console.WriteLine($" : {description}");
    }

    private static void WriteField(string label, string value)
    {
        WriteColored(label + ": ", ConsoleColor.Yellow);
        WriteColoredLine(value, ConsoleColor.White);
    }

    private static void WriteColoredLine(string value, ConsoleColor color)
    {
        WriteColored(value, color);
        Console.WriteLine();
    }

    private static void WriteColored(string value, ConsoleColor color)
    {
        if (Console.IsOutputRedirected)
        {
            Console.Write(value);
            return;
        }

        ConsoleColor previousColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.Write(value);
        }
        finally
        {
            Console.ForegroundColor = previousColor;
        }
    }
}