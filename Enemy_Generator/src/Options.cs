namespace Enemy_Generator;

class Options
{
    static public bool is_verbose { get; set; } = false;
    static public bool needs_help { get; set; } = false;
    static public string json_file_path { get; set; } = "";
    static public bool ValidateDatabase { get; set; } = false;
    static public string DatabaseDirectory { get; set; } = "";
    static public string EnemyFilePath { get; set; } = "";
    static public string Enemy_Name_Search { get; set; } = "";
    static public bool is_Enemy_Name_Search { get; set; } = false;
    static public bool is_Enemy_Name_Random { get; set; } = true;
    static public string type_for_random { get; set; } = "";
    static public bool is_Search_of_enemy { get; set; } = false;
    static public string Search_Input { get; set; } = "";
    static public bool is_export { get; set; } = false;
    static public string export_location { get; set; } = "exports/Enemy.txt";
    static public bool UseImperialUnits { get; set; } = false;
    static public int Num_of_Enemy { get; set; } = 1;
    static public bool RepeatSameRandomEnemy { get; set; } = false;
}