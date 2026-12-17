namespace NPC_Generator;
class Options
{
    public static bool Verbose { get; set; } = false;
    public static bool needs_help { get; set; } = false;
    public static bool is_export { get; set; } = false;
    public static bool is_inport { get; set; } = false;
    public static string export_file_path { get; set; } = "exports/NPC.txt";
    public static string export_fileExtension { get; set; } = ".txt";
    public static string inport_file_path { get; set; } = "";
} 