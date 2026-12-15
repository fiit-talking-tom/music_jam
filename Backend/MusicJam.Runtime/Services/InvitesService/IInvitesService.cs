using MusicJam.Runtime.Models;
using Shared;

namespace MusicJam.Runtime.Services.InvitesService;

public interface IInvitesService
{
    public enum InviteError
    {
        InviteNotFound,
        InvalidCode,
        InvalidLink,
        GameNotFound
    }

    public Task<GameInvite> CreateInvite(Guid gameId);

    public Task<Result<string, InviteError>> JoinGameByCode(Binding? binding, string code);

    public Task<Result<string, InviteError>> JoinGameByLink(Binding? binding, Guid inviteId);
}
