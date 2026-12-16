using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MusicJam.Studio.Models;
using MusicJam.Studio.Models.Users;
using MusicJam.Studio.Storages.TokensStorage;
using Shared.Auth;

namespace MusicJam.Studio.Services.TokensService;

internal class TokensService(
    IOptions<JwtSettings> jwtSettings,
    ITokensStorage tokensStorage)
    : ITokensService
{
    public async Task<AuthTokens> GenerateAuthTokens(User user)
    {
        var refreshToken = GenerateRefreshToken();

        await tokensStorage.SaveTokenHash(
            HashToken(refreshToken),
            DateTime.UtcNow.AddDays(AuthConstants.RefreshTokenLifetimeInDays),
            user.Id);

        return new AuthTokens
        {
            AccessToken = GenerateAccessToken(user),
            RefreshToken = refreshToken,
        };
    }

    public async Task<Guid?> ConsumeRefreshToken(string refreshToken)
    {
        var tokenHash = HashToken(refreshToken);
        return await tokensStorage.ConsumeTokenAsync(tokenHash);
    }

    private string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Value.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Value.Issuer,
            audience: jwtSettings.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(AuthConstants.AccessTokenLifetimeInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(randomBytes);
    }

    private static string HashToken(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(bytes);
        return Convert.ToHexString(hashBytes);
    }
}
