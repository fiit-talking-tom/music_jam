namespace MusicJam.Runtime.Responses.ProcessGame;

public class CloseResponse
{
    public Guid GameId { get; set; }
    public int Cost { get; set; }
    public string Category { get; set; }
    public string CorrectAnswer { get; set; }
}