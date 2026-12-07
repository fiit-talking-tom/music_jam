using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.AddToGame;
using Shared.Auth;
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Services.HubService;
using MusicJam.Runtime.Services.WaitingRoomService;

namespace MusicJam.Runtime.Hubs;

public sealed partial class GameHub
{
    public async Task<JoinResponse> JoinGame(Guid gameId, Role role, string? teamName)
    {
        var binding = new Binding
        {
            SessionId = Context.GetSessionIdOrThrow(),
            GameId = gameId,
            Role = role,
            UserId = Context.GetUserIdOrDefault(),
            TeamName = teamName,
            Connections = [Context.ConnectionId]
        };

        var result = await waitingRoomService.Join(binding);
        if (result.TryGetFault(out var error, out var joinResponse))
        {
            throw hubErrorFactory.Create(error);
        }

        var group = GroupName(gameId);

        await Groups.AddToGroupAsync(Context.ConnectionId, group);
        await Clients.Caller.RoomState(joinResponse.Teams);

        if (joinResponse.Team is not null)
        {
            await Clients.OthersInGroup(group).TeamJoined(joinResponse.Team);
        }

        return joinResponse;
    }

    public async Task LeaveGame(Guid gameId, Guid teamId)
    {
        if (!Context.TryGetBindingByGameId(gameId, out var binding))
        {
            throw hubErrorFactory.Create(IHubService.HubError.GameNotFound);
        }

        var result = await waitingRoomService.LeaveTeam(binding, teamId);
        if (result.TryGetFault(out var error, out var teamBinding))
        {
            throw hubErrorFactory.Create(error);
        }

        await LeaveGameGroupAsync(teamBinding);
    }

    public async Task KickTeam(Guid gameId, Guid teamId)
    {
        if (!Context.TryGetBindingByGameId(gameId, out var binding))
        {
            throw hubErrorFactory.Create(IHubService.HubError.GameNotFound);
        }

        var result = await waitingRoomService.KickTeam(binding, teamId);
        if (result.TryGetFault(out var error, out var teamBinding))
        {
            throw hubErrorFactory.Create(error);
        }

        await LeaveGameGroupAsync(teamBinding);

        foreach (var connectionId in teamBinding.Connections)
        {
            await Clients.Client(connectionId).Kicked();
        }
    }

    private async Task LeaveGameGroupAsync(Binding binding)
    {
        var group = GroupName(binding.GameId);

        foreach (var connectionId in binding.Connections)
        {
            await Groups.RemoveFromGroupAsync(connectionId, group);
        }

        if (binding.TeamId is not null)
        {
            await Clients.Group(group).TeamLeft(binding.TeamId.Value);
        }
    }
}
