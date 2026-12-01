using MusicJam.Runtime.Responses;

namespace MusicJam.Runtime.Hubs;

public sealed partial class GameHub
{
    public async Task<StartRoundResponse> StartRound(Guid gameId, int roundIdx)
    {
        var result = await roomService.StartRound(gameId, roundIdx);
        if (result.TryGetFault(out var error, out var startRoundResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).StartRound(startRoundResponse);
        return startRoundResponse;
    }
    
    public async Task<AskAnswerResponse> AskAnswerResponse(Guid gameId, int cost, string category)
    {
        var result = await roomService.AskAnswer(gameId, cost, category);
        if (result.TryGetFault(out var error, out var askAnswerResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).AskAnswer(askAnswerResponse);
        return askAnswerResponse;
    }
    
    public async Task<EditScoreResponse> EditScore(Guid gameId, Guid teamId, int score)
    {
        var result = await roomService.EditScore(score, gameId, teamId);
        if (result.TryGetFault(out var error, out var editScoreResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).EditScorePlayer(editScoreResponse);
        return editScoreResponse;
    }
    
    public async Task<AnswerResponse> Answer(Guid gameId, Guid teamId, int cost, string category, string requested)
    {
        var result = await roomService.Answer(gameId, teamId, cost, category, requested);
        if (result.TryGetFault(out var error, out var answerResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).Answer(answerResponse);
        return answerResponse;
    }
    
    public async Task<AcceptResponse> Accept(Guid gameId, Guid teamId, int cost, string category, string requested, string correctAnswer)
    {
        var result = await roomService.Accept(gameId, teamId, cost, category, requested, correctAnswer);
        if (result.TryGetFault(out var error, out var acceptResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).Accept(acceptResponse);
        return acceptResponse;
    }
    
    public async Task<RejectResponse> Reject(Guid gameId, Guid teamId)
    {
        var result = await roomService.Reject(gameId, teamId);
        if (result.TryGetFault(out var error, out var rejectResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).Reject(rejectResponse);
        return rejectResponse;
    }
    
    public async Task<CloseResponse> CloseResponse(Guid gameId, int cost, string category, string correctAnswer)
    {
        var result = await roomService.CloseResponse(gameId, cost, category, correctAnswer);
        if (result.TryGetFault(out var error, out var closeResponse))
        {
            throw hubErrorFactoryPlaying.Create(error);
        }
        var group = GroupName(gameId);
        await Clients.OthersInGroup(group).CloseResponse(closeResponse);
        return closeResponse;
    }
}