namespace MusicJam.Runtime.Responses.ProcessGame;

public class RejectResponse
{
    public int Cost { get; set; }
    
    public string Category { get; set; }
    public string TeamName { get; set; }
    
    public Guid TeamId { get; set; }
    
    public int Score { get; set; }
}