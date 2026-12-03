namespace MusicJam.Runtime.Responses;

public class StartRoundResponse
{
    public Guid GameId { get; set; }
    public int RoundIdx { get; set; }
}