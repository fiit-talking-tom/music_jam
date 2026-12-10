using MusicJam.Runtime.Models;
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

        await Clients.Group(GroupName(gameId)).StartRound(startRoundResponse);
        return startRoundResponse;
    }

    public async Task<AskAnswerResponse> AskAnswer(Guid gameId, int roundIdx, int cost, string category)
    {
        var cell = new Cell
        {
            Category = category,
            Cost = cost,
            RoundIdx = roundIdx
        };
        var result = await roomService.AskAnswer(gameId, cell);
        if (result.TryGetFault(out var error, out var askAnswerResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).AskAnswer(askAnswerResponse);
        return askAnswerResponse;
    }

    public async Task<EditScoreResponse> EditScoreTeamPlus(Guid gameId, Guid teamId, int score)
    {
        var result = await roomService.EditScore(score, gameId, teamId);
        if (result.TryGetFault(out var error, out var editScoreResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).EditScoreTeamPlus(editScoreResponse);
        return editScoreResponse;
    }

    public async Task<AnswerResponse> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category)
    {
        var cell = new Cell
        {
            Category = category,
            Cost = cost,
            RoundIdx = roundIdx
        };
        var result = await roomService.Answer(gameId, teamId, cell);
        if (result.TryGetFault(out var error, out var answerResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).Answer(answerResponse);
        return answerResponse;
    }

    public async Task<AcceptResponse> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category,
        int score)
    {
        var cell = new Cell
        {
            Category = category,
            Cost = cost,
            RoundIdx = roundIdx
        };
        var result = await roomService.Accept(gameId, teamId, cell, score);
        if (result.TryGetFault(out var error, out var acceptResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).Accept(acceptResponse);
        return acceptResponse;
    }

    public async Task<RejectResponse> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category,
        int score)
    {
        var cell = new Cell
        {
            Category = category,
            Cost = cost,
            RoundIdx = roundIdx
        };
        var result = await roomService.Reject(gameId, teamId, cell, score);
        if (result.TryGetFault(out var error, out var rejectResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).Reject(rejectResponse);
        return rejectResponse;
    }

    public async Task<ReleaseResponse> ReleaseAnswer(Guid gameId, int roundIdx, int cost, string category)
    {
        var cell = new Cell
        {
            Category = category,
            Cost = cost,
            RoundIdx = roundIdx
        };
        var result = await roomService.ReleaseAnswer(gameId, cell);
        if (result.TryGetFault(out var error, out var releaseAnswerResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).ReleaseAnswer(releaseAnswerResponse);
        return releaseAnswerResponse;
    }

    public async Task<CloseResponse> CloseQuestion(Guid gameId, int roundIdx, int cost, string category)
    {
        var cell = new Cell
        {
            Category = category,
            Cost = cost,
            RoundIdx = roundIdx
        };
        var result = await roomService.CloseQuestion(gameId, cell);
        if (result.TryGetFault(out var error, out var closeResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).CloseQuestion(closeResponse);
        return closeResponse;
    }

    public async Task<CloseGameResponse> CloseGame(Guid gameId)
    {
        var result = await roomService.CloseGame(gameId);
        if (result.TryGetFault(out var error, out var closeGameResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        await Clients.Group(GroupName(gameId)).CloseGame(closeGameResponse);
        return closeGameResponse;
    }
}