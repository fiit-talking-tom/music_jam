using MusicJam.Studio.Models;
using MusicJam.Studio.Models.Users;

namespace MusicJam.Studio.Services.TokensService;

public interface ITokensService
{
    Task<AuthTokens> GenerateAuthTokens(User user);

    Task<Guid?> ConsumeRefreshToken(string refreshToken);
}