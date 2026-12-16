using System.IdentityModel.Tokens.Jwt;
using Shouldly;

namespace Tests.FunctionalTests.Extensions;

public static class StringExtensions
{
    public static void ShouldBeValidAccessToken(this string? token)
    {
        token.ShouldNotBeNullOrWhiteSpace();

        var handler = new JwtSecurityTokenHandler();
        handler.CanReadToken(token).ShouldBeTrue();
    }

    public static void ShouldBeValidRefreshToken(this string? token)
    {
        token.ShouldNotBeNullOrWhiteSpace();

        var buffer = new byte[64];
        var isValidBase64 = Convert.TryFromBase64String(token, buffer, out var bytesWritten);

        isValidBase64.ShouldBeTrue();
        bytesWritten.ShouldBe(64);
    }
}
