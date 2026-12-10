using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.HubService;
using MusicJam.Runtime.Storages.GameStorage;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomLogServiceDecorator(
    IPlayingRoomService roomService,
    IGameStorage gameStorage) : IPlayingRoomService
{
    public async Task<Result<EditScoreResponse, IHubService.HubError>> EditScore(int score, Guid gameId, Guid teamId)
    {
        var result = await roomService.EditScore(score, gameId, teamId);
        if (result.TryGetFault(out var error, out var response))
        {
            return error;
        }

        await WriteLog(gameId, $"Счет команды {response.TeamName} изменился на {score}");
        return response;
    }

    public async Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, Cell cell)
    {
        var result = await roomService.Answer(gameId, teamId, cell);
        if (result.TryGetFault(out var error, out var response))
        {
            return error;
        }

        await WriteLog(gameId, $"Команда {response.TeamName} отвечает");
        return response;
    }

    public async Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, Cell cell,
        int score)
    {
        var result = await roomService.Accept(gameId, teamId, cell, score);
        if (result.TryGetFault(out var error, out var response))
        {
            return error;
        }

        await WriteLog(gameId, $"Команда {response.TeamName} ответила верно");
        return response;
    }

    public async Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, Cell cell,
        int score)
    {
        var result = await roomService.Reject(gameId, teamId, cell, score);
        if (result.TryGetFault(out var error, out var response))
        {
            return error;
        }

        await WriteLog(gameId, $"Команда {response.TeamName} ответила неверно");
        return response;
    }

    public Task<Result<AskAnswerResponse, IHubService.HubError>> AskAnswer(Guid gameId, Cell cell)
    {
        return roomService.AskAnswer(gameId, cell);
    }

    public Task<Result<ReleaseResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, Cell cell)
    {
        return roomService.ReleaseAnswer(gameId, cell);
    }

    public Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int roundIdx)
    {
        return roomService.StartRound(gameId, roundIdx);
    }

    public Task<Result<CloseResponse, IHubService.HubError>> CloseQuestion(Guid gameId, Cell cell)
    {
        return roomService.CloseQuestion(gameId, cell);
    }

    public Task<Result<CloseGameResponse, IHubService.HubError>> CloseGame(Guid gameId)
    {
        return roomService.CloseGame(gameId);
    }

    private async Task<Result<IHubService.HubError>> WriteLog(Guid gameId, string message)
    {
        var game = await gameStorage.Get(gameId);
        if (game is null)
        {
            return IHubService.HubError.GameNotFound;
        }

        await game.SyncLock.WaitAsync();
        try
        {
            game.Logs.AddLog(message);
        }
        finally
        {
            game.SyncLock.Release();
        }

        return Result<IHubService.HubError>.Success();
    }
}