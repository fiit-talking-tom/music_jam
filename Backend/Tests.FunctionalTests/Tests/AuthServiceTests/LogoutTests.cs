using MusicJam.Studio.Services.AuthService;
using Shouldly;
using Tests.FunctionalTests.Fixtures;

namespace Tests.FunctionalTests.Tests.AuthServiceTests;

[Collection(TestCollection.Name)]
public class LogoutTests(TestApplicationFixture fixture) : AuthServiceTestBase(fixture)
{
    [Fact]
    public async Task Logout_WhenTokenIsValid_RevokesRefreshToken()
    {
        await CreateUserAsync(TestUserEmail, TestUserPassword);

        var loginResult = await AuthService.Login(TestLoginRequest);
        var tokens = loginResult.GetValueOrThrow();

        await AuthService.Logout(tokens.RefreshToken);

        var refreshResult = await AuthService.Refresh(tokens.RefreshToken);
        refreshResult.IsSuccess.ShouldBeFalse();
        refreshResult.GetFaultOrThrow().ShouldBe(IAuthService.AuthError.InvalidRefreshToken);
    }

    [Fact]
    public async Task Logout_WhenCalledTwiceWithSameToken_DoesNotThrow()
    {
        await CreateUserAsync(TestUserEmail, TestUserPassword);

        var loginResult = await AuthService.Login(TestLoginRequest);
        var tokens = loginResult.GetValueOrThrow();

        await AuthService.Logout(tokens.RefreshToken);

        await Should.NotThrowAsync(() => AuthService.Logout(tokens.RefreshToken));
    }

    [Theory]
    [InlineData("")]
    [InlineData("non-existent-refresh-token")]
    public async Task Logout_WhenTokenDoesNotExist_DoesNotThrow(string invalidToken)
    {
        await Should.NotThrowAsync(() => AuthService.Logout(invalidToken));
    }
}