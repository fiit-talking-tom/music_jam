using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.HubService;
using Shared;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomService(IGameService gameService) : IPlayingRoomService
{
    public async Task<Result<EditScoreResponse, IHubService.HubError>> EditScore(int score, Guid gameId, Guid teamId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (!game.Teams.TryGetValue(teamId, out var team))
        {
            return IHubService.HubError.TeamNotFound;
        }

        team.Score += score;

        return new EditScoreResponse
        {
            TeamId = teamId,
            TeamName = team.TeamName,
            Score = score
        };
    }

    public async Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, Cell cell)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        var questionResult = GetQuestion(game, cell);
        var question = questionResult.GetValueOrThrow();

        if (game.Blocked.Contains(teamId))
        {
            return IHubService.HubError.YouHaveAlreadyTried;
        }

        await game.SyncLock.WaitAsync();
        try
        {
            return new AnswerResponse
            {
                Category = cell.Category,
                Cost = cell.Cost,
                TeamId = teamId,
                TeamName = game.Teams[teamId].TeamName,
                Requested = question.Requested
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
    }

    public async Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, Cell cell,
        int score)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (!IsValidRoundIdx(cell.RoundIdx, game))
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[cell.RoundIdx].Field;

        if (!field.TryGetValue(cell.Category, out var value) ||
            !value.TryGetValue(cell.Cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        await game.SyncLock.WaitAsync();
        try
        {
            game.Blocked = new List<Guid>();
            game.FieldState[cell.RoundIdx][cell.Category][cell.Cost] = true;
            return new AcceptResponse
            {
                Category = cell.Category,
                Cost = cell.Cost,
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

    public async Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, Cell cell,
        int score)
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
            return new RejectResponse
            {
                TeamId = teamId,
                TeamName = game.Teams[teamId].TeamName,
                Category = cell.Category,
                Cost = cell.Cost,
                Score = score
            };
        }
        finally
        {
            game.SyncLock.Release();
        }
    }

    public async Task<Result<AskAnswerResponse, IHubService.HubError>> AskAnswer(Guid gameId, Cell cell)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (!IsValidRoundIdx(cell.RoundIdx, game))
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[cell.RoundIdx].Field;
        if (!field.TryGetValue(cell.Category, out var value) ||
            !value.TryGetValue(cell.Cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        if (game.FieldState[cell.RoundIdx][cell.Category][cell.Cost])
        {
            return IHubService.HubError.QuestionAlreadyPlayed;
        }

        return new AskAnswerResponse
        {
            GameId = gameId,
            Cost = cell.Cost,
            Category = cell.Category
        };
    }

    public async Task<Result<ReleaseResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, Cell cell)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (!IsValidRoundIdx(cell.RoundIdx, game))
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[cell.RoundIdx].Field;

        if (!field.TryGetValue(cell.Category, out var value) ||
            !value.TryGetValue(cell.Cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        if (game.FieldState[cell.RoundIdx][cell.Category][cell.Cost])
        {
            return IHubService.HubError.QuestionAlreadyPlayed;
        }

        return new ReleaseResponse
        {
            Category = cell.Category,
            Cost = cell.Cost,
            Requested = question.Requested
        };
    }

    public async Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int nextRound)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (!IsValidRoundIdx(nextRound, game))
        {
            return IHubService.HubError.RoundNotFound;
        }

        await game.SyncLock.WaitAsync();

        try
        {
            game.Pack.Rounds[nextRound].State = true;
            game.Status = GameStatus.InProgress;

            return new StartRoundResponse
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

    public async Task<Result<CloseResponse, IHubService.HubError>> CloseQuestion(Guid gameId, Cell cell)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return error;
        }

        if (!IsValidRoundIdx(cell.RoundIdx, game))
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[cell.RoundIdx].Field;

        if (!field.TryGetValue(cell.Category, out var value) ||
            !value.TryGetValue(cell.Cost, out var question))
        {
            return IHubService.HubError.QuestionNotFound;
        }

        await game.SyncLock.WaitAsync();
        try
        {
            game.Blocked = new List<Guid>();
            game.FieldState[cell.RoundIdx][cell.Category][cell.Cost] = true;
            return new CloseResponse
            {
                GameId = gameId,
                Category = cell.Category,
                CorrectAnswer = question.CorrectAnswer,
                Cost = cell.Cost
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

        return new CloseGameResponse
        {
            GameId = gameId
        };
    }

    private static Result<Question, IHubService.HubError> GetQuestion(Game game, Cell cell)
    {
        if (!IsValidRoundIdx(cell.RoundIdx, game))
        {
            return IHubService.HubError.RoundNotFound;
        }

        var field = game.Pack.Rounds[cell.RoundIdx].Field;

        if (!field.TryGetValue(cell.Category, out var value)
            || !value.TryGetValue(cell.Cost, out var question)
            || question is null)
        {
            return IHubService.HubError.QuestionNotFound;
        }

        return question;
    }

    private static bool IsValidRoundIdx(int roundIdx, Game game)
    {
        return roundIdx >= 0 && roundIdx < game.Pack.Rounds.Count;
    }
}
