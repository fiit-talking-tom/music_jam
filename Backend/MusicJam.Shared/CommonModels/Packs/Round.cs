namespace Shared.CommonModels.Packs;

public class Round
{
    
    public string Name { get; set; }
    
    public List<string> Categories { get; set; }
    
    public Dictionary<string, Dictionary<int, Question?>> Field { get; set; }

    public bool State { get; set; } = false;

}
