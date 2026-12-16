using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.TeamService;

public interface ITeamService
{
    public Task<Result<List<TeamResponse>, IHubService.HubError>> GetStatistic(Guid gameId);
}