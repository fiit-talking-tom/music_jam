using Shared.Responses;

namespace MusicJam.Runtime.Responses.Games;

public class CheckStateResponse
{
    public List<int> PlayedRounds { get; set; }
    public List<Guid> Blocked { get; set; }

    public List<RoundResponse> Rounds { get; set; }
}