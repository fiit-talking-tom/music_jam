using System.Diagnostics.CodeAnalysis;
using Shared.Auth;

namespace MusicJam.Studio.Extensions;

public static class HttpRequestExtensions
{
    public static bool TryGetRefreshToken(
        this HttpRequest request,
        [NotNullWhen(true)] out string? refreshToken)
    {
        if (!request.Cookies.TryGetValue(AuthConstants.RefreshToken, out var token)
            || string.IsNullOrWhiteSpace(token))
        {
            refreshToken = null;
            return false;
        }

        refreshToken = token;
        return true;
    }
}
