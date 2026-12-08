using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomService(
    IGameService gameService): IPlayingRoomService
{
    public async Task<Result<EditScoreResponse, IHubService.HubError>> EditScore(int score, Guid gameId, Guid teamId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (game.Teams.TryGetValue(teamId, out var team))
        {
            game.Logs.Add($"Счет команды {game.Teams[teamId]} изменился на {score}");
            team.Score += score;
            return new EditScoreResponse()
            {
                TeamId = teamId,
                TeamName = team.TeamName,
                Score = score
            };
        }

        return IHubService.HubError.TeamNotFound;
    }

    public async Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (roundIdx < 0 || roundIdx >= game.Pack.Rounds.Count)
        {
            return IHubService.HubError.RoundNotFound;
        }
        
        var field = game.Pack.Rounds[roundIdx].Field;
        
        if (!field.TryGetValue(category, out var value) ||
            !value.TryGetValue(cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        if (game.Blocked.Contains(teamId))
        {
            return IHubService.HubError.YouHaveAlreadyTried;
        }
        await game.SyncLock.WaitAsync();
        try
        {
            game.Logs.Add($"Команда {game.Teams[teamId]} отвечает");
            return new AnswerResponse()
            {
                Category = category,
                Cost = cost,
                TeamId = teamId,
                TeamName = game.Teams[teamId].TeamName,
                Requested = question.Requested,
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
    }

    public async Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category, int score)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }
        if (roundIdx < 0 || roundIdx >= game.Pack.Rounds.Count)
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[roundIdx].Field;
        
        if (!field.TryGetValue(category, out var value) ||
            !value.TryGetValue(cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }
        await game.SyncLock.WaitAsync();
        try
        {
            game.Blocked = new();
            game.FieldState[roundIdx][category][cost] = true;
            game.Logs.Add($"Команда {game.Teams[teamId]} ответила верно");
            return new AcceptResponse()
            {
                Category = category,
                Cost = cost,
                CorrectAnswer = question.CorrectAnswer,
                Requested = question.Requested,
                TeamName = game.Teams[teamId].TeamName,
                TeamId = teamId,
                Score = score
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
        
    }

    public async Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        await game.SyncLock.WaitAsync();
        try
        {
            game.Blocked.Add(teamId);
            game.Logs.Add($"Команда {game.Teams[teamId]} ответила неверно");
            return new RejectResponse()
            {
                TeamId = teamId,
                TeamName = game.Teams[teamId].TeamName,
                Category = category,
                Cost = cost,
                Score = score
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
    }

    public async Task<Result<AskAnswerResponse, IHubService.HubError>> AskAnswer(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }
        if (roundIdx < 0 || roundIdx >= game.Pack.Rounds.Count)
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[roundIdx].Field;
        
        if (!field.TryGetValue(category, out var value) ||
            !value.TryGetValue(cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        if (game.FieldState[roundIdx][category][cost])
        {
            return IHubService.HubError.QuestionAlreadyPlayed;
        }
        
        return new AskAnswerResponse()
        {
            GameId = gameId,
            Cost = cost,
            Category = category
        };
    }

    public async Task<Result<ReleaseResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }
        if (roundIdx < 0 || roundIdx >= game.Pack.Rounds.Count)
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[roundIdx].Field;
        
        if (!field.TryGetValue(category, out var value) ||
            !value.TryGetValue(cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        if (game.FieldState[roundIdx][category][cost])
        {
            return IHubService.HubError.QuestionAlreadyPlayed;
        }

        return new ReleaseResponse()
        {
            Category = category,
            Cost = cost,
            Requested = question.Requested,
        };
    }

    public async Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int nextRound)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }
        
        if (nextRound < 0 || nextRound >= game.Pack.Rounds.Count)
        {
            return IHubService.HubError.RoundNotFound;
        }
        await game.SyncLock.WaitAsync();

        try
        {
            game.Pack.Rounds[nextRound].State = true;

            return new StartRoundResponse()
            {
                GameId = gameId,
                RoundIdx = nextRound
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
    }

    public async Task<Result<CloseResponse, IHubService.HubError>> CloseQuestion(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }
        if (roundIdx < 0 || roundIdx >= game.Pack.Rounds.Count)
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[roundIdx].Field;
        
        if (!field.TryGetValue(category, out var value) ||
            !value.TryGetValue(cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }
        await game.SyncLock.WaitAsync();
        try
        {
            game.Blocked = new();
            game.FieldState[roundIdx][category][cost] = true;
            return new CloseResponse()
            {
                GameId = gameId,
                Category = category,
                CorrectAnswer = question.CorrectAnswer,
                Cost = cost
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
        
    }
    
    public async Task<Result<CloseGameResponse, IHubService.HubError>> CloseGame(Guid gameId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }
        return new CloseGameResponse()
        {
            GameId = gameId,
        };
    }
}