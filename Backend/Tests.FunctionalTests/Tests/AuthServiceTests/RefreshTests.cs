using MusicJam.Studio.Services.AuthService;
using Shouldly;
using Tests.FunctionalTests.Extensions;
using Tests.FunctionalTests.Fixtures;

namespace Tests.FunctionalTests.Tests.AuthServiceTests;

[Collection(TestCollection.Name)]
public class RefreshTests(TestApplicationFixture fixture) : AuthServiceTestBase(fixture)
{
    [Fact]
    public async Task Refresh_WhenTokenIsValid_ReturnsNewAuthTokensAndRevokesOld()
    {
        await CreateUserAsync(TestUserEmail, TestUserPassword);

        var loginResult = await AuthService.Login(TestLoginRequest);
        var initialTokens = loginResult.GetValueOrThrow();

        var refreshResult = await AuthService.Refresh(initialTokens.RefreshToken);

        refreshResult.IsSuccess.ShouldBeTrue();

        var authTokens = refreshResult.GetValueOrThrow();
        authTokens.ShouldNotBeNull();
        authTokens.AccessToken.ShouldBeValidAccessToken();
        authTokens.RefreshToken.ShouldBeValidRefreshToken();
        authTokens.RefreshToken.ShouldNotBe(initialTokens.RefreshToken);

        var reuseResult = await AuthService.Refresh(initialTokens.RefreshToken);
        reuseResult.IsSuccess.ShouldBeFalse();
        reuseResult.GetFaultOrThrow().ShouldBe(IAuthService.AuthError.InvalidRefreshToken);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-token")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA==")]
    public async Task Refresh_WhenTokenDoesNotExist_ReturnsInvalidRefreshToken(string invalidToken)
    {
        var result = await AuthService.Refresh(invalidToken);

        result.IsSuccess.ShouldBeFalse();
        result.GetFaultOrThrow().ShouldBe(IAuthService.AuthError.InvalidRefreshToken);
    }

    [Fact]
    public async Task Refresh_AfterLogout_ReturnsInvalidRefreshToken()
    {
        await CreateUserAsync(TestUserEmail, TestUserPassword);

        var loginResult = await AuthService.Login(TestLoginRequest);
        var initialTokens = loginResult.GetValueOrThrow();

        await AuthService.Logout(initialTokens.RefreshToken);

        var refreshResult = await AuthService.Refresh(initialTokens.RefreshToken);

        refreshResult.IsSuccess.ShouldBeFalse();
        refreshResult.GetFaultOrThrow().ShouldBe(IAuthService.AuthError.InvalidRefreshToken);
    }
}