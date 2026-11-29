using MusicJam.Studio.Helpers;
using MusicJam.Studio.Models.Agreements;
using MusicJam.Studio.Models.Users;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Services.AgreementsService;
using MusicJam.Studio.Services.TokenService;
using MusicJam.Studio.Storages.UsersStorage;
using Shared;

namespace MusicJam.Studio.Services.AuthService;

internal class AuthService(
    IUserStorage userStorage,
    ITokenService tokenService,
    IAgreementsService agreementsService)
    : IAuthService
{
    private static readonly AgreementType[] RequiredAgreementTypes = [AgreementType.PrivacyPolicy, AgreementType.Terms];

    public async Task<Result<string, IAuthService.AuthError>> Login(LoginRequest request)
    {
        var user = await userStorage.GetUserByEmail(request.Email);
        if (user is null)
        {
            return IAuthService.AuthError.UserNotFound;
        }

        if (!PasswordHelper.Verify(request.Password, user.Password))
        {
            return IAuthService.AuthError.InvalidPassword;
        }

        return tokenService.GenerateToken(user);
    }

    public async Task<Result<string, IAuthService.AuthError>> Register(RegisterRequest request)
    {
        if (!request.IsPrivacyPolicyAccepted)
        {
            return IAuthService.AuthError.PrivacyPolicyNotAccepted;
        }

        var user = await userStorage.GetUserByEmail(request.Email);
        if (user is not null)
        {
            return IAuthService.AuthError.SameEmailAlreadyExists;
        }

        if (!PasswordHelper.IsStrongPassword(request.Password))
        {
            return IAuthService.AuthError.WeakPassword;
        }

        var passwordHash = PasswordHelper.Hash(request.Password);

        user = new User(request.Email, passwordHash, request.Username);
        var savedUser = await userStorage.SaveUser(user);

        var acceptanceResult = await agreementsService
            .CreateUserAgreementAcceptances(savedUser.Id, RequiredAgreementTypes);
        acceptanceResult.EnsureSuccess();

        return tokenService.GenerateToken(savedUser);
    }
}
