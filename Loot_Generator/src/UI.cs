using System.Text;

namespace Loot_Generator;

internal static class UI
{
    public static void PrintHelp()
    {
        Console.WriteLine("Utilisation : butin --lieu <endroit> [options]");
        Console.WriteLine();
        Console.WriteLine("Génère du butin adapté à l'endroit où le groupe l'a trouvé.");
        Console.WriteLine("Choisissez directement le lieu de rencontre.");
        Console.WriteLine();
        Console.WriteLine("Options :");
        Console.WriteLine("  -l, --lieu <endroit>    forêt, montagne, grotte, désert, marais, arctique, côte, ville, donjon ou ruines");
        Console.WriteLine("  -c, --nombre <n>        Nombre d'objets (défaut : 5, de 1 à 100)");
        Console.WriteLine("      --seed <n>          Graine aléatoire pour reproduire le résultat");
        Console.WriteLine("  -e, --export <chemin>   Exporter en .txt ou .json");
        Console.WriteLine("      --list-locations    Afficher les lieux disponibles");
        Console.WriteLine("  -h, --help              Afficher cette aide");
        Console.WriteLine();
        Console.WriteLine("Exemple :");
        Console.WriteLine("  dotnet run -- --lieu arctique --nombre 6 --seed 42 --export exports/butin-arctique.json");
    }

    public static string FormatReport(LootReport report)
    {
        var output = new StringBuilder();
        output.AppendLine($"Butin trouvé : {report.Location}");
        output.AppendLine(new string('-', 32));
        for (var index = 0; index < report.Items.Count; index++)
        {
            var item = report.Items[index];
            output.AppendLine($"{index + 1}. {item.Name} ({item.Value})");
            output.AppendLine($"   {item.Description}");
        }

        return output.ToString();
    }
}