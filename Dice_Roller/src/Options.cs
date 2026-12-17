namespace Dice_Roller;

class Options
{
    public bool is_Verbose { get; set; } = false;

    public int DiceValue { get; set; } = 20;
    public bool is_DiceValue_set { get; set;} = false;

    public int num_of_dice { get; set; } = 1;
    public bool is_num_of_dice_set { get; set;} = false;

    public int Modifiers { get; set;} = 0;
    public bool is_Modifiers_set { get; set;} = false;

    public bool is_Carac_mode { get; set;} = false;
    public bool is_invalid_command { get; set;} = false;
    public bool needs_help { get; set; } = false;

    public bool is_times_set {get; set; } = false;
    public int times { get; set;} = 1;
}