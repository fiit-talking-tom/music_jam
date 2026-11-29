using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Factories.HubErrorFactory;
using MusicJam.Runtime.Services.PlayingRoomService;
using MusicJam.Runtime.Services.WaitingRoomService;

namespace MusicJam.Runtime.Hubs;

public sealed partial class GameHub(
    IPlayingRoomService roomService,
    IWaitingRoomService waitingRoomService,
    IHubErrorFactory<IWaitingRoomService.WaitingRoomError> hubErrorFactoryWaiting,
    IHubErrorFactory<IPlayingRoomService.PlayingRoomError> hubErrorFactoryPlaying) : Hub<IGameClient>
{
    public const string Path = "/api/runtime/hub";

    private static string GroupName(Guid gameId) => $"game:{gameId}";

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (await waitingRoomService.Disconnect(Context.ConnectionId) is { } disconnected)
        {
            await Clients.Group(GroupName(disconnected.GameId)).TeamUpdated(disconnected.Team);
        }

        await base.OnDisconnectedAsync(exception);
    }
}
