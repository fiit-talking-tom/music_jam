namespace MusicJam.Runtime.Responses.Games;

public class TeamResponse
{
    public Guid TeamId { get; set; }
    public string TeamName { get; set; }
    
    public int Score { get; set; }
}