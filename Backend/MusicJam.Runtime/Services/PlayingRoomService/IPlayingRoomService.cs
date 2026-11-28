
using MusicJam.Runtime.Responses;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public interface IPlayingRoomService
{
    enum PlayingRoomError
    {
        PlayerNotFound
    }
    public Task<EditScoreResponse> EditScore(int score, Guid gameId, Guid teamId);
}