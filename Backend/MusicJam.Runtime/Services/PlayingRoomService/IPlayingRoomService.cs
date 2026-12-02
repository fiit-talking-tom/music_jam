
using MusicJam.Runtime.Responses;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public interface IPlayingRoomService
{
    enum PlayingRoomError
    {
        PlayerNotFound,
        TeamNotFound
    }
    public Task<Result<EditScoreResponse, PlayingRoomError>> EditScore(int score, Guid gameId, Guid teamId);

    public Task<Result<AnswerResponse, PlayingRoomError>> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category);
    
    public Task<Result<AcceptResponse, PlayingRoomError>> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score);

    public Task<Result<RejectResponse, PlayingRoomError>> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score);
    
    public Task<Result<AskAnswerResponse, PlayingRoomError>> AskAnswer(Guid gameId, int cost, string category);

    
    public Task<Result<StartRoundResponse, PlayingRoomError>> StartRound(Guid gameId, int roundIdx);
    
    public Task<Result<CloseResponse, PlayingRoomError>> CloseResponse(Guid gameId, int roundIdx, int cost, string category);

}