using MusicJam.Studio.Models;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Responses.Users;
using Shared;

namespace MusicJam.Studio.Services.AuthService;

public interface IAuthService
{
    public enum AuthError
    {
        UserNotFound,
        InvalidPassword,
        WeakPassword,
        SameEmailAlreadyExists,
        PrivacyPolicyNotAccepted,
        InvalidRefreshToken
    }

    Task<Result<AuthTokens, AuthError>> Login(LoginRequest request);

    Task<Result<AuthTokens, AuthError>> Register(RegisterRequest request);

    Task<Result<AuthTokens, AuthError>> Refresh(string refreshToken);

    Task<Result<AuthTokens>> Logout(string refreshToken);

    Task<Result<CurrentUserResponse, AuthError>> GetCurrentUser(Guid userId);
}
