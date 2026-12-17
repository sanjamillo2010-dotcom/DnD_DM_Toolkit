namespace Enemy_Generator;

class Senses
{
    public int darkvision { get; set; } = 0;
    public int blindsight { get; set; } = 0;
    public int truesight { get; set; } = 0;
    public int tremorsense { get; set; } = 0;
    public int passivePerception { get; set; } = 0;
    public bool blindBeyondRadius { get; set; } = false;
    public string notes { get; set; } = "";
}