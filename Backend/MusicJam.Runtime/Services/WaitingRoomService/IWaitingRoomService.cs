using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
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
        NotHost,
        Forbidden,
        TeamBindingNotFound,
        TeamNotFound
    }

    Task<Result<JoinResponse, WaitingRoomError>> Join(Binding binding);

    Task<Result<WaitingRoomError>> LeaveTeam(Binding teamBinding, Guid teamId);

    Task<DisconnectedTeam?> Disconnect(string connectionId);

    Task<Result<WaitingRoomError>> KickTeam(Binding hostBinding, Guid teamId);
}
