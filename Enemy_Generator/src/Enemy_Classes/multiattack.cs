namespace Enemy_Generator;

class Multiattack
{
    public string description { get; set; } = "";
    public List<List<Sequence>> sequences { get; set; } = new();
}

class Sequence
{
    public string name { get; set; } = "";
    public int count { get; set; } = 0;
    public string countExpression { get; set; } = "";
    public string type { get; set; } = "";
}