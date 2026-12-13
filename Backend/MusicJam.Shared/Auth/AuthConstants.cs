namespace Shared.Auth;

public abstract class AuthConstants
{
    public const string DefaultAuthorizationScheme = "AccountJwtTokenScheme";
    public const string AccessToken = "X-Access-Token";
    public const string RefreshToken = "X-Refresh-Token";
    public const int AccessTokenLifetimeInMinutes = 3;
    public const int RefreshTokenLifetimeInDays = 7;
}
