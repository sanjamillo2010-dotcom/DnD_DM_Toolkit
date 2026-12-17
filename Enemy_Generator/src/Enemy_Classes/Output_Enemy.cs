namespace Enemy_Generator;

class Output_Enemy
{
    static public string id { get; set; } = "";
    static public string name { get; set; } = "";
    static public string source { get; set; } = "";
    static public string type { get; set; } = "";
    static public string subtype { get; set; } = "";
    static public string size { get; set; } = "";
    static public string alignment { get; set; } = "";
    static public double challengeRating { get; set; }
    static public string experiencePoints { get; set; } = "";
    static public string proficiencyBonus { get; set; } = "";
    static public Export_Base_Values base_Values { get; set; } = new Export_Base_Values();
    static public armorClassDetails[] armorClassDetails { get; set; } = [];
    static public savingThrows savingThrows { get; set; } = new savingThrows();
    static public Skills skills { get; set; } = new Skills();
    static public DamageVulnerabilities damageVulnerabilities { get; set; } = new DamageVulnerabilities();
    static public DamageResistances damageResistances { get; set; } = new DamageResistances();
    static public DamageImmunities damageImmunities { get; set; } = new DamageImmunities();
    static public ConditionImmunities conditionImmunities { get; set; } = new ConditionImmunities();
    static public Senses senses { get; set; } = new Senses();
    static public Languages languages { get; set; } = new Languages();
    static public Multiattack multiattack { get; set; } = new Multiattack();
    static public Attack[] attacks { get; set; } = [];
    static public Action[] actions { get; set; } = [];
    static public Abilitie[] abilities { get; set; } = [];
    static public Spellcasting[] spellcastings { get; set; } = [];
    static public Action[] reactions { get; set; } = [];
    static public LegendaryAction[] legendaryActions { get; set; } = [];
    static public string[] relatedForms { get; set; } = [];
    static public string description { get; set; } = "";

    public static void Set_Output_Enemy()
    {
        Set_main_Values();
        Set_Bace_Values();
        Set_Other_Values();
    }

    private static void Set_main_Values()
    {
        id = Enemy_Root_Data.id;
        name = Enemy_Root_Data.name;
        source = Enemy_Root_Data.source;
        type = Enemy_Root_Data.type;
        subtype = Enemy_Root_Data.subtype;
        size = Enemy_Root_Data.size;
        alignment = Enemy_Root_Data.alignment;
        challengeRating = Enemy_Root_Data.challengeRating;
        experiencePoints = Enemy_Root_Data.experiencePoints;
        proficiencyBonus = Enemy_Root_Data.proficiencyBonus;
    }

    private static void Set_Bace_Values()
    {
        base_Values.hitDice = Enemy_Root_Data.BaseValues.hitDice;
        Dice hitPointsRoll = Enemy_Root_Data.BaseValues.hitPointsRoll;
        int numberOfDice = int.Parse(hitPointsRoll.NumOfDice);
        int dieValue = int.Parse(hitPointsRoll.DiceValue);
        int hitPoints = int.Parse(hitPointsRoll.Mod);

        for (int i = 0; i < numberOfDice; i++)
        {
            hitPoints += Random.Shared.Next(1, dieValue + 1);
        }

        base_Values.hitPoints = hitPoints;
        base_Values.armorClass = Enemy_Root_Data.BaseValues.armorClass;
        base_Values.speed = Enemy_Root_Data.BaseValues.speed;
        base_Values.carac = Enemy_Root_Data.BaseValues.carac;
    }

    private static void Set_Other_Values()
    {
        armorClassDetails = Enemy_Root_Data.armorClassDetails;
        savingThrows = Enemy_Root_Data.savingThrows;
        skills = Enemy_Root_Data.skills;
        damageVulnerabilities = Enemy_Root_Data.damageVulnerabilities;
        damageResistances = Enemy_Root_Data.damageResistances;
        damageImmunities = Enemy_Root_Data.damageImmunities;
        conditionImmunities = Enemy_Root_Data.conditionImmunities;
        senses = Enemy_Root_Data.senses;
        languages = Enemy_Root_Data.languages;
        multiattack = Enemy_Root_Data.multiattack;
        attacks = Enemy_Root_Data.attacks;
        actions = Enemy_Root_Data.actions;
        abilities = Enemy_Root_Data.abilities;
        spellcastings = Enemy_Root_Data.spellcastings;
        reactions = Enemy_Root_Data.reactions;
        legendaryActions = Enemy_Root_Data.legendaryActions;
        relatedForms = Enemy_Root_Data.relatedForms;
        description = Enemy_Root_Data.description;
    }
}

class Export_Base_Values
{
    public Dice hitDice { get; set; } = new Dice();
    public int hitPoints { get; set; } = 0;
    public int armorClass { get; set; } = 0;
    public speed speed { get; set; } = new speed();
    public carac carac { get; set; } = new carac();
}
