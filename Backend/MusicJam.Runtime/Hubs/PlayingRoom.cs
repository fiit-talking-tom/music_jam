using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.ProcessGame;

namespace MusicJam.Runtime.Hubs;

public sealed partial class GameHub
{
    public async Task<StartRoundResponse> StartRound(Guid gameId, int roundIdx)
    {
        var result = await roomService.StartRound(gameId, roundIdx);
        if (result.TryGetFault(out var error, out var startRoundResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.StartRound(startRoundResponse);
        return startRoundResponse;
    }
    
    public async Task<AskAnswerResponse> AskAnswerResponse(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await roomService.AskAnswer(gameId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var askAnswerResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.AskAnswer(askAnswerResponse);
        return askAnswerResponse;
    }
    
    public async Task<EditScoreResponse> EditScore(Guid gameId, Guid teamId, int score)
    {
        var result = await roomService.EditScore(score, gameId, teamId);
        if (result.TryGetFault(out var error, out var editScoreResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.EditScorePlayer(editScoreResponse);
        return editScoreResponse;
    }
    
    public async Task<AnswerResponse> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category)
    {
        var result = await roomService.Answer(gameId, teamId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var answerResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.Answer(answerResponse);
        return answerResponse;
    }
    
    public async Task<AcceptResponse> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category, int score)
    {
        var result = await roomService.Accept(gameId, teamId, roundIdx, cost, category, score);
        if (result.TryGetFault(out var error, out var acceptResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.Accept(acceptResponse);
        return acceptResponse;
    }
    
    public async Task<RejectResponse> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category, int score)
    {
        var result = await roomService.Reject(gameId, teamId, roundIdx, cost, category, score);
        if (result.TryGetFault(out var error, out var rejectResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.Reject(rejectResponse);
        return rejectResponse;
    }
    
    public async Task<ReleaseResponse> ReleaseResponse(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await roomService.ReleaseAnswer(gameId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var releaseResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.ReleaseAnswer(releaseResponse);
        return releaseResponse;
    }
    
    public async Task<CloseResponse> CloseQuestion(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await roomService.CloseQuestion(gameId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var closeResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.CloseQuestion(closeResponse);
        return closeResponse;
    }
    
    public async Task<CloseGameResponse> CloseGame(Guid gameId)
    {
        var result = await roomService.CloseGame(gameId);
        if (result.TryGetFault(out var error, out var closeGameResponse))
        {
            throw hubErrorFactory.Create(error);
        }
        await Clients.All.CloseGame(closeGameResponse);
        return closeGameResponse;
    }
}