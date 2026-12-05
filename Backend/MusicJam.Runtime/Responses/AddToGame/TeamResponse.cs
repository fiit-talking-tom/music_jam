namespace MusicJam.Runtime.Responses.AddToGame;

public class TeamResponse
{
    public Guid TeamId { get; set; }
    public string TeamName { get; set; }
    
    public int Score { get; set; }
}