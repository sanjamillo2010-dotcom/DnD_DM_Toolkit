using System.Text.Json.Serialization;

namespace Encounter_runner;

class Enemy
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Subtype { get; set; } = "";
    [JsonIgnore]
    public string Category { get; set; } = "";
    public double ChallengeRating { get; set; }
    public int ExperiencePoints { get; set; }
    public BaseValues BaseValues { get; set; } = new();
    public List<Ability> Abilities { get; set; } = [];
    public List<Ability> Attacks { get; set; } = [];
    public List<Ability> Actions { get; set; } = [];
    [JsonIgnore]
    public int HitPoints { get; set; }
    [JsonIgnore]
    public int CurrentHitPoints { get; set; }
    [JsonIgnore]
    public int DexterityModifier => (int)Math.Floor((BaseValues.Dexterity - 10) / 2.0);
    [JsonIgnore]
    public string CombatName { get; set; } = "";

    public Enemy Copy() => new()
    {
        Id = Id,
        Name = Name,
        Type = Type,
        Subtype = Subtype,
        Category = Category,
        ChallengeRating = ChallengeRating,
        ExperiencePoints = ExperiencePoints,
        BaseValues = BaseValues,
        Abilities = Abilities,
        Attacks = Attacks,
        Actions = Actions,
        HitPoints = BaseValues.HitPoints,
        CurrentHitPoints = BaseValues.HitPoints
    };
}