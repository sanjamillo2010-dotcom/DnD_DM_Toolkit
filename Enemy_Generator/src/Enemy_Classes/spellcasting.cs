namespace Enemy_Generator;

class Spellcasting
{
    public int level { get; set; } = 0;
    public string ability { get; set; } = "";
    public int saveDc { get; set; } = 0;
    public int attackBonus { get; set; } = 0;
    public string spellList { get; set; } = "";
    public Dictionary<string, int> slots { get; set; } = [];
    public string[] componentsRequired { get; set; } = [];
    public Spell[] spells { get; set; } = [];
}

class Spell
{
    public string name { get; set; } = "";
    public int level { get; set; } = 0;
    public Usage usage { get; set; } = new Usage();
    public string notes { get; set; } = "";
}