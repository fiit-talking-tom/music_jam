using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public interface IPlayingRoomService
{
    public Task<Result<EditScoreResponse, IHubService.HubError>> EditScore(int score, Guid gameId, Guid teamId);

    public Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, Cell cell);

    public Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, Cell cell, int score);

    public Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, Cell cell, int score);

    public Task<Result<AskQuestionResponse, IHubService.HubError>> AskQuestion(Guid gameId, Cell cell);

    public Task<Result<ReleaseAnswerResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, Cell cell);

    public Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int roundIdx);

    public Task<Result<CloseQuestionResponse, IHubService.HubError>> CloseQuestion(Guid gameId, Cell cell);
}
