using MusicJam.Studio.Services.AuthService;
using Shouldly;
using Tests.FunctionalTests.Extensions;
using Tests.FunctionalTests.Fixtures;

namespace Tests.FunctionalTests.Tests.AuthServiceTests;

[Collection(TestCollection.Name)]
public class LoginTests(TestApplicationFixture fixture) : AuthServiceTestBase(fixture)
{
    [Fact]
    public async Task Login_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var result = await AuthService.Login(TestLoginRequest);

        result.IsSuccess.ShouldBeFalse();
        result.GetFaultOrThrow().ShouldBe(IAuthService.AuthError.UserNotFound);
    }

    [Fact]
    public async Task Login_WhenUserExists_ReturnsAccessToken()
    {
        await CreateUserAsync(TestUserEmail, TestUserPassword);

        var result = await AuthService.Login(TestLoginRequest);
        result.IsSuccess.ShouldBeTrue();

        var authTokens = result.GetValueOrDefault();
        authTokens.ShouldNotBeNull();
        authTokens.AccessToken.ShouldBeValidAccessToken();
        authTokens.RefreshToken.ShouldBeValidRefreshToken();
    }
}
