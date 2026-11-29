using Microsoft.AspNetCore.Localization;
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
                Score = score
            };
        }

        return IPlayingRoomService.PlayingRoomError.PlayerNotFound;
    }

    public async Task<Result<AnswerResponse, IPlayingRoomService.PlayingRoomError>> Answer(Guid gameId, Guid teamId, int cost, string category, string requested)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        return new AnswerResponse()
        {
            Category = category,
            Cost = cost,
            TeamId = teamId,
            Requested = requested
        };
    }

    public async Task<Result<AcceptResponse, IPlayingRoomService.PlayingRoomError>> Accept(Guid gameId, int cost, string category, string requested, string correctAnswer)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        return new AcceptResponse()
        {
            Category = category,
            Cost = cost,
            CorrectAnswer = correctAnswer,
            Requested = requested
        };
    }

    public async Task<Result<RejectResponse, IPlayingRoomService.PlayingRoomError>> Reject(Guid gameId, Guid teamId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IPlayingRoomService.PlayingRoomError.TeamNotFound;
        }

        return new RejectResponse()
        {
            TeamId = teamId
        };
    }
}