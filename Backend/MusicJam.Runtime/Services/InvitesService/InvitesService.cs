using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Storages.GameStorage;
using MusicJam.Runtime.Storages.InvitesStorage;
using Shared;

namespace MusicJam.Runtime.Services.InvitesService;

internal class InvitesService(
    IOptions<EnvironmentSettings> environmentSettings,
    IInvitesStorage invitesStorage,
    IGameStorage gameStorage)
    : IInvitesService
{
    private const string WaitingRoomPath = "waiting-room";
    private const string PlayingRoomPath = "playing";

    private const int CodeLength = 6;
    private const string CodeAlphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    private string BaseUrl => environmentSettings.Value.BaseUrl;

    public async Task<GameInvite> CreateInvite(Guid gameId)
    {
        var inviteId = Guid.NewGuid();

        var invite = new GameInvite
        {
            InviteId = inviteId,
            GameId = gameId,
            Code = GenerateCode(),
            Link = BuildInviteLink(inviteId)
        };

        await invitesStorage.SaveInvite(invite);

        return invite;
    }

    public async Task<Result<string, IInvitesService.InviteError>> JoinGameByCode(Binding? binding, string code)
    {
        code = code.Trim().ToUpperInvariant();

        if (!IsValidCode(code))
        {
            return IInvitesService.InviteError.InvalidCode;
        }

        var invite = await invitesStorage.GetInviteByCode(code);

        return await GetJoinGameUrl(binding, invite);
    }

    public async Task<Result<string, IInvitesService.InviteError>> JoinGameByLink(Binding? binding, Guid inviteId)
    {
        if (inviteId == Guid.Empty)
        {
            return IInvitesService.InviteError.InvalidLink;
        }

        var invite = await invitesStorage.GetInviteById(inviteId);
        var result = await GetJoinGameUrl(binding, invite);

        if (result.TryGetFault(out var fault, out var relativeUrl))
        {
            return fault;
        }

        return $"{BaseUrl}{relativeUrl}";
    }

    private async Task<Result<string, IInvitesService.InviteError>> GetJoinGameUrl(Binding? binding, GameInvite? invite)
    {
        if (invite is null)
        {
            return IInvitesService.InviteError.InviteNotFound;
        }

        var game = await gameStorage.Get(invite.GameId);
        if (game is null)
        {
            return IInvitesService.InviteError.GameNotFound;
        }

        return GetGameRoomUrl(binding, game.GameId, game.Status);
    }

    private static Result<string, IInvitesService.InviteError> GetGameRoomUrl(
        Binding? binding,
        Guid gameId,
        GameStatus status)
    {
        return status switch
        {
            GameStatus.Pending => BuildRelativeUrl(gameId, WaitingRoomPath),

            GameStatus.InProgress when HasPlayerJoinedBefore(binding, gameId) =>
                BuildRelativeUrl(gameId, PlayingRoomPath),

            GameStatus.InProgress or GameStatus.Finished =>
                IInvitesService.InviteError.GameNotFound,

            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }

    private static bool HasPlayerJoinedBefore(Binding? binding, Guid gameId)
    {
        return binding is not null && binding.IsForGame(gameId);
    }

    private static bool IsValidCode(string code)
    {
        return code.Length == CodeLength && code.All(CodeAlphabet.Contains);
    }

    private static string GenerateCode()
    {
        return RandomNumberGenerator.GetString(CodeAlphabet, CodeLength);
    }

    private static string BuildRelativeUrl(Guid gameId, string roomName)
    {
        return $"/games/{gameId}/{roomName}";
    }

    private string BuildInviteLink(Guid inviteId)
    {
        return $"{BaseUrl}/api/runtime/invites/join-game/by-link?inviteId={inviteId}";
    }
}
