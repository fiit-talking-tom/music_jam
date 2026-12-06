using MusicJam.Studio.Helpers;
using MusicJam.Studio.Models;
using MusicJam.Studio.Models.Users;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Responses.Users;
using MusicJam.Studio.Services.TokensService;
using MusicJam.Studio.Storages.UsersStorage;
using Shared;

namespace MusicJam.Studio.Services.AuthService;

internal class AuthService(
    IUserStorage userStorage,
    ITokensService tokensService)
    : IAuthService
{
    public async Task<Result<AuthTokens, IAuthService.AuthError>> Login(LoginRequest request)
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

        return await tokensService.GenerateAuthTokens(user);
    }

    public async Task<Result<AuthTokens, IAuthService.AuthError>> Register(RegisterRequest request)
    {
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
        var saved = await userStorage.SaveUser(user);

        return await tokensService.GenerateAuthTokens(saved);
    }

    public async Task<Result<AuthTokens, IAuthService.AuthError>> Refresh(string refreshToken)
    {
        var userId = await tokensService.ConsumeRefreshToken(refreshToken);
        if (userId is null)
        {
            return IAuthService.AuthError.InvalidRefreshToken;
        }

        var user = await userStorage.GetUserById(userId.Value);
        if (user is null)
        {
            return IAuthService.AuthError.UserNotFound;
        }

        return await tokensService.GenerateAuthTokens(user);
    }

    public async Task<Result<AuthTokens>> Logout(string refreshToken)
    {
        await tokensService.ConsumeRefreshToken(refreshToken);
        return Result<AuthTokens>.Success();
    }

    public async Task<Result<CurrentUserResponse, IAuthService.AuthError>> GetCurrentUser(Guid userId)
    {
        var user = await userStorage.GetUserById(userId);
        if (user is null)
        {
            return IAuthService.AuthError.UserNotFound;
        }

        return new CurrentUserResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
        };
    }
}
