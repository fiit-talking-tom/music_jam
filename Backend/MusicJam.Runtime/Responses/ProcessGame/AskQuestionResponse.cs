namespace MusicJam.Runtime.Responses.ProcessGame;

public class AskQuestionResponse
{
    public Guid GameId { get; set; }
    public int Cost { get; set; }
    public string Category { get; set; }
    public string Requested { get; set; }
}
