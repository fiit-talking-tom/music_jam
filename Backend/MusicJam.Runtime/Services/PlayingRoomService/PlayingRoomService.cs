using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Services.GameService;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomService(
    IGameService gameService): IPlayingRoomService
{
    public async Task<Result<EditScoreResponse, IPlayingRoomService.PlayingRoomError>> EditScore(int score, Guid gameId, Guid teamId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        if (game.Teams.TryGetValue(teamId, out var team))
        {
            team.Score += score;
            return new EditScoreResponse()
            {
                TeamId = teamId,
                TeamName = team.TeamName,
                Score = score
            };
        }

        return IPlayingRoomService.PlayingRoomError.PlayerNotFound;
    }

    public async Task<Result<AnswerResponse, IPlayingRoomService.PlayingRoomError>> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        var question = game.Pack.Rounds[roundIdx].Field[category][cost];
        await game.SyncLock.WaitAsync();
        try
        {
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

    public async Task<Result<AcceptResponse, IPlayingRoomService.PlayingRoomError>> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category, int score)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }
        var question = game.Pack.Rounds[roundIdx].Field[category][cost];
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

    public async Task<Result<RejectResponse, IPlayingRoomService.PlayingRoomError>> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }
        return new RejectResponse()
        {
            TeamId = teamId,
            TeamName = game.Teams[teamId].TeamName,
            Category = category,
            Cost = cost,
            Score = score
        };
    }

    public async Task<Result<AskAnswerResponse, IPlayingRoomService.PlayingRoomError>> AskAnswer(Guid gameId, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        return new AskAnswerResponse()
        {
            GameId = gameId,
            Cost = cost,
            Category = category
        };
    }

    public async Task<Result<StartRoundResponse, IPlayingRoomService.PlayingRoomError>> StartRound(Guid gameId, int nextRound)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        game.Pack.Rounds[nextRound].State = true;
        return new StartRoundResponse()
        {
            GameId = gameId,
            RoundIdx = nextRound
        };
    }

    public async Task<Result<CloseResponse, IPlayingRoomService.PlayingRoomError>> CloseResponse(Guid gameId, int roundIdx, int cost, string category)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }
        var question = game.Pack.Rounds[roundIdx].Field[category][cost];
        return new CloseResponse()
        {
            GameId = gameId,
            Category = category,
            CorrectAnswer = question.CorrectAnswer,
            Cost = cost
        };
    }
}