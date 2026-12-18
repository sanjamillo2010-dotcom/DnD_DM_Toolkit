namespace Enemy_Generator;

internal static class DatabaseValidator
{
    public static int ValidateDirectory(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            Console.Error.WriteLine($"Le dossier de la base des ennemis n'existe pas : {directoryPath}");
            return 2;
        }

        string[] files = Directory.GetFiles(directoryPath, "*.json", SearchOption.AllDirectories)
            .OrderBy(filePath => filePath, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (files.Length == 0)
        {
            Console.Error.WriteLine($"Aucun fichier JSON trouvé dans la base des ennemis : {directoryPath}");
            return 2;
        }

        int failures = 0;
        foreach (string filePath in files)
        {
            try
            {
                Enemy_Root_Data.Set_Root_Data(filePath);
            }
            catch (Exception exception)
            {
                failures++;
                Console.Error.WriteLine($"{Path.GetRelativePath(directoryPath, filePath)}: {exception.GetType().Name}: {exception.Message}");
            }
        }

        Console.WriteLine($"{files.Length} fiches vérifiées : {files.Length - failures} valides, {failures} en erreur.");
        return failures == 0 ? 0 : 1;
    }

    public static string FindDefaultDirectory()
    {
        foreach (string startPath in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            DirectoryInfo? directory = new(startPath);
            while (directory is not null)
            {
                string candidate = Path.Combine(directory.FullName, "conf", "Enemy_Generator", "Enemy_Database", "enemies");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }
        }

        throw new DirectoryNotFoundException(
            "Impossible de trouver conf/Enemy_Generator/Enemy_Database/enemies. Indiquez son chemin avec --validate-database.");
    }
}
