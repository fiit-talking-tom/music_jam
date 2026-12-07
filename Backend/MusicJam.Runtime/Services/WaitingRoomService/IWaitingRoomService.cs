using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.WaitingRoomService;

public interface IWaitingRoomService
{
    public const int MaxTeamNameLength = 50;

    Task<Result<JoinResponse, IHubService.HubError>> Join(Binding binding);

    Task<Result<Binding, IHubService.HubError>> LeaveTeam(Binding teamBinding, Guid teamId);

    Task<DisconnectedTeam?> Disconnect(string connectionId);

    Task<Result<Binding, IHubService.HubError>> KickTeam(Binding hostBinding, Guid teamId);
}
