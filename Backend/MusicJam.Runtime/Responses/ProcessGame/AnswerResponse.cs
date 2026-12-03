namespace MusicJam.Runtime.Responses.ProcessGame;

public class AnswerResponse
{
    public string TeamName { get; set; }
    
    public Guid TeamId { get; set; }
    
    public int Cost { get; set; }
    
    public string Category { get; set; }
    
    public string Requested { get; set; }
}