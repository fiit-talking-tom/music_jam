using MusicJam.Studio.Helpers;
using MusicJam.Studio.Infrastructure.Entities;
using MusicJam.Studio.Models.Agreements;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Services.AuthService;
using Tests.FunctionalTests.Fixtures;

namespace Tests.FunctionalTests.Tests.AuthServiceTests;

public abstract class AuthServiceTestBase(TestApplicationFixture fixture)
    : FunctionalTestBase(fixture), IAsyncLifetime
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

    public new async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await CreateAgreementsAsync();
    }

    protected async Task CreateUserAsync(string email, string password)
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
    }

    protected async Task CreateAgreementsAsync()
    {
        foreach (var type in Enum.GetValues<AgreementType>())
        {
            await SeedAsync(new Agreement
            {
                Type = type,
                Content = "test content",
                Hash = Random.Shared.NextInt64(),
                PublishedAt = DateTime.UtcNow,
                IsActive = true,
            });
        }
    }
}
