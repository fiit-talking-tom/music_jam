using MusicJam.Studio.Requests.Auth;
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
        PrivacyPolicyNotAccepted
    }

    Task<Result<string, AuthError>> Login(LoginRequest request);

    Task<Result<string, AuthError>> Register(RegisterRequest request);
}
