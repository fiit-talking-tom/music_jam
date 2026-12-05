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
    }

    Task<Result<string, AuthError>> Login(LoginRequest request);

    Task<Result<string, AuthError>> Register(RegisterRequest request);

    Task<Result<CurrentUserResponse, AuthError>> GetCurrentUser(Guid userId);
}
