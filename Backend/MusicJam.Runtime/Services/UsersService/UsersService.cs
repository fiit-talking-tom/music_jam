using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Storages.GameStorage;
using Shared;

namespace MusicJam.Runtime.Services.UsersService;

public class UsersService(IGameStorage gameStorage) : IUsersService
{
    public async Task<Result<CheckRoleResponse?, IUsersService.UserError>> GetRole(Guid gameId, Guid sessionId)
    {
        var game = await gameStorage.Get(gameId);
        if (game is null)
        {
            return IUsersService.UserError.GameNotFound;
        }

        if (game.HostSessionId == sessionId)
        {
            return new CheckRoleResponse { Role = Role.Host };
        }

        if (game.FindViewerBySession(sessionId))
        {
            return new CheckRoleResponse { Role = Role.Viewer };
        }

        var team = game.FindTeamBySession(sessionId);
        if (team is not null)
        {
            return new CheckRoleResponse { Role = Role.Player, TeamId = team.TeamId, TeamName = team.TeamName };
        }

        return Result<CheckRoleResponse?, IUsersService.UserError>.Success(null);
    }

    public async Task<Result<bool, IUsersService.UserError>> IsHost(Guid gameId, Guid? userId)
    {
        var game = await gameStorage.Get(gameId);
        if (game is null)
        {
            return IUsersService.UserError.GameNotFound;
        }

        return userId is not null && userId == game.HostId;
    }
}
