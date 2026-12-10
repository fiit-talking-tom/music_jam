using Microsoft.AspNetCore.SignalR;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Factories.HubErrorFactory;
using MusicJam.Runtime.Services.HubService;
using MusicJam.Runtime.Services.PlayingRoomService;
using MusicJam.Runtime.Services.WaitingRoomService;
using MusicJam.Runtime.Storages.BindingsStorage;

namespace MusicJam.Runtime.Hubs;

public sealed partial class GameHub(
    IPlayingRoomService roomService,
    IWaitingRoomService waitingRoomService,
    IHubErrorFactory<IHubService.HubError> hubErrorFactory,
    IBindingsStorage bindingsStorage) : Hub<IGameClient>
{
    public const string Path = "/api/runtime/hub";

    public static string GroupName(Guid gameId)
    {
        return $"game:{gameId}";
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (await waitingRoomService.Disconnect(Context.ConnectionId) is { } disconnected)
        {
            await Clients.Group(GroupName(disconnected.GameId)).TeamUpdated(disconnected.Team);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public async Task ConnectGame(Guid gameId)
    {
        var sessionId = Context.GetSessionIdOrThrow();
        var binding = await bindingsStorage.GetBinding(sessionId);
        if (binding is null || binding.GameId != gameId)
        {
            throw hubErrorFactory.Create(IHubService.HubError.GameNotFound);
        }

        if (binding.Connections.Add(Context.ConnectionId))
        {
            await bindingsStorage.AddOrUpdate(binding);
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(gameId));
    }
}