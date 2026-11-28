using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
using Shared.Auth;

namespace MusicJam.Runtime.Hubs;

public sealed partial class GameHub
{
    public async Task<> EditScore(Guid gameId, Guid teamId, int score)
    {
        var sessionId = GetSessionId();
        Guid? userId = Context.User?.Identity?.IsAuthenticated == true ? Context.User.GetUserId() : null;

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
}