namespace Encounter_runner;

internal sealed record Thresholds(int PartySize, int Easy, int Medium, int Hard, int Deadly)
{
    public int For(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => Easy,
        Difficulty.Medium => Medium,
        Difficulty.Hard => Hard,
        Difficulty.Deadly => Deadly,
        _ => Medium
    };
}