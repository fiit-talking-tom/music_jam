using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Responses.Games;

public class ActiveGameInfo
{
    public Guid GameId { get; set; }

    public Guid PackId { get; set; }

    public GameStatus GameStatus { get; set; }
}
