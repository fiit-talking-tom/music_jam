using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Services.GameService;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomService(
    IGameService gameService): IPlayingRoomService
{
    public async Task<EditScoreResponse> EditScore(int score, Guid gameId, Guid teamId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return 
        }
    }
}