using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.WaitingRoomService;

public interface IWaitingRoomService
{
    public const int MaxTeamNameLength = 50;

    enum WaitingRoomError
    {
        EmptyName,
        LongName,
        AlreadyInRoom,
        NameTaken,
        NotYourTeam,
        GameNotFound,
        GameAlreadyStarted,
        InvalidRole,
        NotHost
    }

    Task<Result<JoinResponse, IHubService.HubError>> Join(Binding binding);

    Task<Result<IHubService.HubError>> Leave(Guid sessionId, Guid gameId, Guid teamId);

    Task<DisconnectedTeam?> Disconnect(string connectionId);
}
