using MusicJam.Studio.Helpers;
using MusicJam.Studio.Infrastructure.Entities;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Services.AuthService;
using Tests.FunctionalTests.Fixtures;

namespace Tests.FunctionalTests.Tests.AuthServiceTests;

public abstract class AuthServiceTestBase(TestApplicationFixture fixture) : FunctionalTestBase(fixture)
{
    protected IAuthService AuthService => GetService<IAuthService>();

    protected const string TestUserName = "John Doe";
    protected const string TestUserEmail = "test@example.com";
    protected const string TestUserPassword = "d764%%GVH@vq";
    
    protected readonly LoginRequest TestLoginRequest = new()
    {
        Email = TestUserEmail,
        Password = TestUserPassword,
    };

    protected async Task<User> CreateUserAsync(string email, string password)
    {
        var user = new User
        {
            Username = TestUserName,
            Email = email,
            PasswordHash = PasswordHelper.Hash(password),
            Packs = [],
            Questions = []
        };

        await SeedAsync(user);

        return user;
    }
}
