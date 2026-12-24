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
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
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
    }

    public async Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, Cell cell)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            var questionResult = GetQuestion(game, cell);
            var question = questionResult.GetValueOrThrow();

            if (!game.Teams.TryGetValue(teamId, out var team))
            {
                return IHubService.HubError.TeamNotFound;
            }

            if (game.Blocked.Contains(teamId))
            {
                return IHubService.HubError.YouHaveAlreadyTried;
            }

            if (!game.FieldState.IsCellPlaying(cell))
            {
                return IHubService.HubError.CellNotAvailable;
            }

            game.FieldState.SetCellTeamRespondingState(cell);

            return new AnswerResponse
            {
                Category = cell.Category,
                Cost = cell.Cost,
                TeamId = teamId,
                TeamName = team.TeamName,
                Requested = question.Requested
            };
        }
    }

    public async Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, Cell cell,
        int score)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            var questionResult = GetQuestion(game, cell);
            var question = questionResult.GetValueOrThrow();

            if (!game.Teams.TryGetValue(teamId, out var team))
            {
                return IHubService.HubError.TeamNotFound;
            }

            if (!game.FieldState.IsCellTeamResponding(cell))
            {
                return IHubService.HubError.CellNotAvailable;
            }

            game.FieldState.SetCellReleasingAnswerState(cell);
            game.Blocked = [];

            return new AcceptResponse
            {
                Category = cell.Category,
                Cost = cell.Cost,
                CorrectAnswer = question.CorrectAnswer,
                Requested = question.Requested,
                TeamName = team.TeamName,
                TeamId = teamId,
                Score = score
            };
        }
    }

    public async Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, Cell cell,
        int score)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            var questionResult = GetQuestion(game, cell);
            questionResult.EnsureSuccess();

            if (!game.Teams.TryGetValue(teamId, out var team))
            {
                return IHubService.HubError.TeamNotFound;
            }

            if (!game.FieldState.IsCellTeamResponding(cell))
            {
                return IHubService.HubError.CellNotAvailable;
            }

            game.FieldState.SetCellPlayingState(cell);
            game.Blocked.Add(teamId);

            return new RejectResponse
            {
                TeamId = teamId,
                TeamName = team.TeamName,
                Category = cell.Category,
                Cost = cell.Cost,
                Score = score
            };
        }
    }

    public async Task<Result<AskQuestionResponse, IHubService.HubError>> AskQuestion(Guid gameId, Cell cell)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            var questionResult = GetQuestion(game, cell);
            var question = questionResult.GetValueOrThrow();

            if (!game.FieldState.IsCellNotPlayed(cell))
            {
                return IHubService.HubError.CellNotAvailable;
            }

            game.FieldState.SetCellPlayingState(cell);

            return new AskQuestionResponse
            {
                GameId = gameId,
                Cost = cell.Cost,
                Category = cell.Category,
                Requested = question.Requested,
            };
        }
    }

    public async Task<Result<ReleaseAnswerResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, Cell cell)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            var questionResult = GetQuestion(game, cell);
            var question = questionResult.GetValueOrThrow();

            // todo статусы нужно уточнить. написал так, чтобы точно не возникло проблем с поведением фронтенда
            if (game.FieldState.IsCellNotPlayed(cell) || game.FieldState.IsCellAlreadyPlayed(cell))
            {
                return IHubService.HubError.CellNotAvailable;
            }

            game.FieldState.SetCellReleasingAnswerState(cell);

            return new ReleaseAnswerResponse
            {
                Category = cell.Category,
                Cost = cell.Cost,
                Requested = question.Requested,
                CorrectAnswer = question.CorrectAnswer,
            };
        }
    }

    public async Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int nextRound)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            if (!IsValidRoundIdx(nextRound, game))
            {
                return IHubService.HubError.RoundNotFound;
            }

            game.Pack.Rounds[nextRound].State = true;
            game.Status = GameStatus.InProgress;

            return new StartRoundResponse
            {
                GameId = gameId,
                RoundIdx = nextRound
            };
        }
    }

    public async Task<Result<CloseQuestionResponse, IHubService.HubError>> CloseQuestion(Guid gameId, Cell cell)
    {
        var gameResult = await gameService.Get(gameId);
        var game = gameResult.GetValueOrThrow();

        lock (game.Lock)
        {
            var questionResult = GetQuestion(game, cell);
            questionResult.EnsureSuccess();

            if (!game.FieldState.IsCellReleasingAnswer(cell))
            {
                return IHubService.HubError.CellNotAvailable;
            }

            game.FieldState.SetCellPlayedState(cell);
            game.Blocked = [];

            return new CloseQuestionResponse
            {
                GameId = gameId,
                Category = cell.Category,
                Cost = cell.Cost
            };
        }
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
