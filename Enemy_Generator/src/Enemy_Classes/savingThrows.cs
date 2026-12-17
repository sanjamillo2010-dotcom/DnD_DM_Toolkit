namespace Enemy_Generator;

class savingThrows
{
    public string[] SavingThrows { get; set; } = [];
}

class SavingThrow
{
    public string ability { get; set; } = "";
    public int dc { get; set; }
    public string onSuccess { get; set; } = "";
}

class AttackVariant
{
    public string name { get; set; } = "";
    public Damage[] damage { get; set; } = [];
    public Damage[] damageOptions { get; set; } = [];
    public SavingThrow savingThrow { get; set; } = new SavingThrow();
}

class ActionVariant : AttackVariant
{
}