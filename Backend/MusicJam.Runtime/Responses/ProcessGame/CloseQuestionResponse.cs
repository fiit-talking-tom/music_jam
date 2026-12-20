namespace MusicJam.Runtime.Responses.ProcessGame;

public class CloseQuestionResponse
{
    public Guid GameId { get; set; }

    public int Cost { get; set; }

    public string Category { get; set; }
}
