using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.TeamService;

public class TeamServiceLoggerDecorator(
    ITeamService teamService,
    ILogger<TeamServiceLoggerDecorator> logger) : ITeamService
{
    public async Task<Result<List<TeamResponse>, IHubService.HubError>> GetStatistic(Guid gameId)
    {
        logger.LogInformation(
            "Get statistics. GameId: {gameId}",
            gameId);
        var result = await teamService.GetStatistic(gameId);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to get statistioc. GameId: {gameId} with error = {StatusCode}",
                gameId,
                error);
            return error;
        }

        logger.LogInformation(
            "Successfully got statistic. GameId: {gameId}",
            gameId);
        return response;
    }
}