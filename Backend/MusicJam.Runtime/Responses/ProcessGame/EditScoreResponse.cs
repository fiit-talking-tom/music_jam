namespace MusicJam.Runtime.Responses.ProcessGame;

public class EditScoreResponse
{
    public string TeamName { get; set; }
    
    public Guid TeamId { get; set; }
    public int Score { get; set; }
}