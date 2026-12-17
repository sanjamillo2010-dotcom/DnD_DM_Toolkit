namespace Enemy_Generator;

class Dice
{
    public string DiceValue { get; set; } = "0";
    public string NumOfDice { get; set; } = "0";
    public string Mod { get; set; } = "0";
}

class Damage
{
    public Dice dice { get; set; } = new Dice();
    public string type { get; set; } = "";
    public string notes { get; set; } = "";
    public SavingThrow savingThrow { get; set; } = new SavingThrow();
}