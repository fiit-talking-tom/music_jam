using Shared.Auth;
using MusicJam.Studio.Models;

namespace MusicJam.Studio.Extensions;

public static class HttpResponseExtensions
{
    private const string RefreshCookiePath = "/api/auth";

    public static void SetAuthTokenCookies(this HttpResponse response, AuthTokens authTokens)
    {
        response.SetAccessTokenCookie(authTokens.AccessToken);
        response.SetRefreshTokenCookie(authTokens.RefreshToken);
    }

    private static void SetAccessTokenCookie(this HttpResponse response, string token)
    {
        var expires = DateTimeOffset.UtcNow.AddMinutes(AuthConstants.AccessTokenLifetimeInMinutes);

        response.Cookies.Append(
            AuthConstants.AccessToken,
            token,
            GetCookieOptions(expires, path: "/"));
    }

    private static void SetRefreshTokenCookie(this HttpResponse response, string token)
    {
        var expires = DateTimeOffset.UtcNow.AddDays(AuthConstants.RefreshTokenLifetimeInDays);

        response.Cookies.Append(
            AuthConstants.RefreshToken,
            token,
            GetCookieOptions(expires, path: RefreshCookiePath));
    }

    public static void RemoveAuthTokenCookies(this HttpResponse response)
    {
        response.Cookies.Delete(AuthConstants.AccessToken, GetCookieOptions(path: "/"));
        response.Cookies.Delete(AuthConstants.RefreshToken, GetCookieOptions(path: RefreshCookiePath));
    }

    private static CookieOptions GetCookieOptions(DateTimeOffset? expires = null, string path = "/") => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = path,
        Expires = expires
    };
}
