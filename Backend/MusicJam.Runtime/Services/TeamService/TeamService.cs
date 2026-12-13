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
        if (result.TryGetFault(out var error, out var game))
        {
            return IHubService.HubError.GameNotFound;
        }

        var response = game.Teams
            .Select(x => new TeamResponse
            {
                TeamId = x.Key,
                TeamName = x.Value.TeamName,
                Score = x.Value.Score
            })
            .OrderDescending()
            .ToList();
        return response;
    }
}