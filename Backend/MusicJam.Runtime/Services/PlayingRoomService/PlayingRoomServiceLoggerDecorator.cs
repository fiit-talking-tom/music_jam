using MusicJam.Runtime.Responses;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomServiceLoggerDecorator: IPlayingRoomService
{
    public Task<EditScoreResponse> EditScore(int score, Guid gameId, Guid teamId)
    {
        throw new NotImplementedException();
    }
}