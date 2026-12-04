using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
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
            throw hubErrorFactory.Create(IWaitingRoomService.WaitingRoomError.GameNotFound);
        }

        var result = await waitingRoomService.LeaveTeam(binding, teamId);
        if (result.TryGetFault(out var error))
        {
            throw hubErrorFactory.Create(error);
        }

        await LeaveGameGroupAsync(gameId, teamId);
    }

    public async Task KickTeam(Guid gameId, Guid teamId)
    {
        if (!Context.TryGetBindingByGameId(gameId, out var binding))
        {
            throw hubErrorFactory.Create(IWaitingRoomService.WaitingRoomError.GameNotFound);
        }

        var result = await waitingRoomService.KickTeam(binding, teamId);
        if (result.TryGetFault(out var error))
        {
            throw hubErrorFactory.Create(error);
        }

        await LeaveGameGroupAsync(gameId, teamId);
    }

    private async Task LeaveGameGroupAsync(Guid gameId, Guid teamId)
    {
        var group = GroupName(gameId);

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
        await Clients.Group(group).TeamLeft(teamId);
    }
}
