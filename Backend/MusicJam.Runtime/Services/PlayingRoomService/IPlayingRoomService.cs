
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public interface IPlayingRoomService
{
    public Task<Result<EditScoreResponse, IHubService.HubError>> EditScore(int score, Guid gameId, Guid teamId);

    public Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category);
    
    public Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score);

    public Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score);
    
    public Task<Result<AskAnswerResponse, IHubService.HubError>> AskAnswer(Guid gameId, int roundIdx, int cost, string category);
    
    public Task<Result<ReleaseResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, int roundIdx, int cost, string category);


    
    public Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int roundIdx);
    
    public Task<Result<CloseResponse, IHubService.HubError>> CloseQuestion(Guid gameId, int roundIdx, int cost, string category);
    
    public Task<Result<CloseGameResponse, IHubService.HubError>> CloseGame(Guid gameId);
}