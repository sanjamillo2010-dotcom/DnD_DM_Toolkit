namespace Enemy_Generator;

class Usage
{
    public string type { get; set; } = "";
    public int times { get; set; } = 0;
    public Dice dice { get; set; } = new Dice();
    public int minValue { get; set; } = 0;
    public string[] restTypes { get; set; } = [];
}