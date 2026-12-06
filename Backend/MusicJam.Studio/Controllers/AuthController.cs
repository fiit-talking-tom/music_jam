using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Studio.Constants;
using MusicJam.Studio.Extensions;
using MusicJam.Studio.Requests.Auth;
using MusicJam.Studio.Responses.Users;
using MusicJam.Studio.Services.AuthService;
using Shared.Auth;
using Shared.Errors;

namespace MusicJam.Studio.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IAuthService authService,
    IApiErrorFactory<IAuthService.AuthError> apiErrorFactory)
    : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Login([FromBody] LoginRequest request)
    {
        var loginResult = await authService.Login(request);
        if (loginResult.TryGetFault(out var error, out var token))
        {
            return ErrorResponse(error);
        }

        Response.SetAccessTokenCookie(token);

        return Ok();
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Register([FromBody] RegisterRequest request)
    {
        var registerResult = await authService.Register(request);
        if (registerResult.TryGetFault(out var error, out var token))
        {
            return ErrorResponse(error);
        }

        Response.SetAccessTokenCookie(token);

        return Created();
    }

    [HttpPost("logout")]
    [Authorize(AuthenticationSchemes = AuthConstants.DefaultAuthorizationScheme)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult Logout()
    {
        Response.RemoveAccessTokenCookie();

        return Ok();
    }

    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = AuthConstants.DefaultAuthorizationScheme)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CurrentUserResponse>> Me()
    {
        var userId = User.GetUserIdOrThrow();
        var result = await authService.GetCurrentUser(userId);
        if (result.TryGetFault(out var error, out var currentUserResponse))
        {
            return ErrorResponse(error);
        }

        return currentUserResponse;
    }

    private ActionResult ErrorResponse(IAuthService.AuthError error)
    {
        return error switch
        {
            IAuthService.AuthError.UserNotFound => apiErrorFactory.NotFound(error),
            IAuthService.AuthError.InvalidPassword => apiErrorFactory.BadRequest(error),
            IAuthService.AuthError.WeakPassword => apiErrorFactory.BadRequest(error),
            IAuthService.AuthError.SameEmailAlreadyExists => apiErrorFactory.Conflict(error),
            _ => apiErrorFactory.ServerError(error)
        };
    }
}
