namespace Enemy_Generator;

class Attack
{
    public string name { get; set; } = "";
    public string description { get; set; } = "";
    public string attackType { get; set; } = "";
    public string attackKind { get; set; } = "";
    public int attackBonus { get; set; }
    public int reach { get; set; }
    public int rangeNormal { get; set; }
    public long rangeLong { get; set; }
    public Damage[] damage { get; set; } = [];
    public Damage[] damageOptions { get; set; } = [];
    public SavingThrow savingThrow { get; set; } = new SavingThrow();
    public Usage usage { get; set; } = new Usage();
    public AttackVariant[] variants { get; set; } = [];
}