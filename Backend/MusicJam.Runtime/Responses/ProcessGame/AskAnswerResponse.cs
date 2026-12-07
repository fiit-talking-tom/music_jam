namespace MusicJam.Runtime.Responses.ProcessGame;

public class AskAnswerResponse
{
    public Guid GameId { get; set; }
    public int Cost { get; set; }
    public string Category { get; set; }
}