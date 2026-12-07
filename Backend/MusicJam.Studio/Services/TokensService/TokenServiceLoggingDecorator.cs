using MusicJam.Studio.Models;
using MusicJam.Studio.Models.Users;
using MusicJam.Studio.Telemetry;

namespace MusicJam.Studio.Services.TokensService;

public class TokenServiceLoggingDecorator(
    ITokensService tokensService,
    ILogger<TokenServiceLoggingDecorator> logger) : ITokensService
{
    public async Task<AuthTokens> GenerateAuthTokens(User user)
    {
        using var activity = StudioActivitySource.Source.StartActivity("TokenService.GenerateAuthTokens");
        activity?.SetTag("user.id", user.Id);
        
        logger.LogInformation(
            "GenerateAuthToken with userId = {userId}",
            user.Id);

        var tokenResult = await tokensService.GenerateAuthTokens(user);

        logger.LogInformation(
            "GenerateAuthToken with userId = {userId} finished successfully",
            user.Id);

        return tokenResult;
    }

    public async Task<Guid?> ConsumeRefreshToken(string refreshToken)
    {
        using var activity = StudioActivitySource.Source.StartActivity("TokenService.ConsumeRefreshToken");
        
        logger.LogInformation(
            "ConsumeRefreshToken");

        var tokenResult = await tokensService.ConsumeRefreshToken(refreshToken);
        
        logger.LogInformation(
            "ConsumeRefreshToken was succressfull ");

        return tokenResult;
    }
}