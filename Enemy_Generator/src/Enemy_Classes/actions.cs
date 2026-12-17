namespace Enemy_Generator;

class Action
{
    public string name { get; set; } = "";
    public string description { get; set; } = "";
    public Usage usage { get; set; } = new Usage();
    public SavingThrow savingThrow { get; set; } = new SavingThrow();
    public Damage[] damage { get; set; } = [];
    public Damage[] damageOptions { get; set; } = [];
    public ActionVariant[] variants { get; set; } = [];
}