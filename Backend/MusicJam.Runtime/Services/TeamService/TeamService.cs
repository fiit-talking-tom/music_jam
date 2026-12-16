using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.TeamService;

public class TeamService(IGameService gameService) : ITeamService
{
    public async Task<Result<List<TeamResponse>, IHubService.HubError>> GetStatistic(Guid gameId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out _, out var game))
        {
            return IHubService.HubError.GameNotFound;
        }

        var response = game.Teams.Values
            .Select(ConvertToTeamResponse)
            .OrderByDescending(t => t.Score)
            .ThenBy(t => t.TeamName)
            .ToList();

        return response;
    }

    private static TeamResponse ConvertToTeamResponse(Team team)
    {
        return new TeamResponse
        {
            TeamId = team.TeamId,
            TeamName = team.TeamName,
            Score = team.Score
        };
    }
}
