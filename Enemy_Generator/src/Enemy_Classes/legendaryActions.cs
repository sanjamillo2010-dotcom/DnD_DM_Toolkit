namespace Enemy_Generator;

class LegendaryAction
{
    public string name { get; set; } = "";
    public string description { get; set; } = "";
    public int cost { get; set; } = 0;
    public int attackBonus { get; set; } = 0;
    public SavingThrow savingThrow { get; set; } = new SavingThrow();
    public Damage[] damage { get; set; } = [];
    public Damage[] damageOptions { get; set; } = [];
}