namespace MusicJam.Runtime.Responses;

public class AskAnswerResponse
{
    public Guid GameId { get; set; }
    public int Cost { get; set; }
    public string Category { get; set; }
}