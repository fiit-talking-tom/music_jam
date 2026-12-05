namespace MusicJam.Runtime.Responses.ProcessGame;

public class StartRoundResponse
{
    public Guid GameId { get; set; }
    public int RoundIdx { get; set; }
}