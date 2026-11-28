namespace Shared.CommonModels.Packs;

public enum State
{
    Played,
    NotPlayed
}
public class Round
{
    
    public string Name { get; set; }
    
    public List<string> Categories { get; set; }
    
    public Dictionary<string, Dictionary<int, Question?>> Field { get; set; }

    public State State { get; set; } = State.NotPlayed;

}
