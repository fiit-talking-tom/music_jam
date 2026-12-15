using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Storages.InvitesStorage;
using Shared;

namespace MusicJam.Runtime.Services.InvitesService;

internal class InvitesService(
    IOptions<EnvironmentSettings> environmentSettings,
    IInvitesStorage invitesStorage,
    IGameService gameService)
    : IInvitesService
{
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

    public async Task<Result<string, IInvitesService.InviteError>> JoinGameByCode(string code)
    {
        code = code.Trim().ToUpperInvariant();

        if (!IsValidCode(code))
        {
            return IInvitesService.InviteError.InvalidCode;
        }

        var invite = await invitesStorage.GetInviteByCode(code);

        return await GetGameUrl(invite, isAbsolute: true);
    }

    public async Task<Result<string, IInvitesService.InviteError>> JoinGameByLink(Guid inviteId)
    {
        if (inviteId == Guid.Empty)
        {
            return IInvitesService.InviteError.InvalidLink;
        }

        var invite = await invitesStorage.GetInviteById(inviteId);

        return await GetGameUrl(invite, isAbsolute: false);
    }

    private async Task<Result<string, IInvitesService.InviteError>> GetGameUrl(
        GameInvite? invite,
        bool isAbsolute)
    {
        if (invite is null)
        {
            return IInvitesService.InviteError.InviteNotFound;
        }

        var result = await gameService.Get(invite.GameId);

        if (result.TryGetFault(out _, out var game)
            || game.Status is not (GameStatus.Pending or GameStatus.InProgress))
        {
            return IInvitesService.InviteError.GameNotFound;
        }

        var url = BuildGameUrl(game);

        return isAbsolute ? $"{BaseUrl}{url}" : url;
    }

    private static bool IsValidCode(string code)
    {
        return code.Length == CodeLength && code.All(c => CodeAlphabet.Contains(c));
    }

    private static string GenerateCode()
    {
        return RandomNumberGenerator.GetString(CodeAlphabet, CodeLength);
    }

    private string BuildGameUrl(Game game)
    {
        var roomName = game.Status == GameStatus.InProgress
            ? "playing"
            : "waiting-room";

        return $"/games/{game.GameId}/{roomName}";
    }

    private string BuildInviteLink(Guid inviteId)
    {
        return $"{BaseUrl}/api/runtime/invites/join-game/by-link?inviteId={inviteId}";
    }
}
