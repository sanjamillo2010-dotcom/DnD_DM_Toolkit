using System.Runtime.CompilerServices;

namespace CR_Calculator;

class Options
{
    static public int Num_of_PC {get; set;} = 1; 
    static public int PC_level {get; set;} = 1; 
    static public int[] PC_levels {get; set;} = [];
    static public int Difficulty {get; set;} = 2;
    static public int XP_Budgets {get; set;} = 0;
    static public int Max_monsters {get; set;} = 4;
    static public string? Json_report_path {get; set;}
    static public bool is_verbose {get; set;} = false;
    static public bool need_help {get; set;} = false;
    static public bool is_multy_level {get; set;} = false;
}