namespace Loot_Generator;

internal static class Program
{
	public static int Main(string[] args)
	{
		try
		{
			var options = Options.Parse(args);
			if (options.Help)
			{
				UI.PrintHelp();
				return 0;
			}

			if (options.ListLocations)
			{
				foreach (var location in LootGenerator.Locations)
				{
					Console.WriteLine(location);
				}

				return 0;
			}

			if (string.IsNullOrWhiteSpace(options.Location))
			{
				throw new ArgumentException("Indiquez un lieu avec --lieu ou utilisez --liste-lieux.");
			}

			var report = LootGenerator.Generate(options.Location, options.Count, options.Seed);
			var output = UI.FormatReport(report);
			Console.Write(output);

			if (options.ExportPath is not null)
			{
				LootGenerator.Export(report, options.ExportPath);
				Console.WriteLine($"Butin exporté vers {options.ExportPath}");
			}

			return 0;
		}
		catch (ArgumentException exception)
		{
			Console.Error.WriteLine($"Erreur : {exception.Message}");
			Console.Error.WriteLine("Utilisez --aide pour afficher l'aide.");
			return 2;
		}
		catch (IOException exception)
		{
			Console.Error.WriteLine($"Erreur de fichier : {exception.Message}");
			return 2;
		}
		catch (System.Text.Json.JsonException exception)
		{
			Console.Error.WriteLine($"Données de butin invalides : {exception.Message}");
			return 2;
		}
	}
}