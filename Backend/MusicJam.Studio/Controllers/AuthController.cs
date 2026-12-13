using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        if (loginResult.TryGetFault(out var error, out var authTokens))
        {
            return ErrorResponse(error);
        }

        Response.SetAuthTokenCookies(authTokens);

        return Ok();
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Register([FromBody] RegisterRequest request)
    {
        var registerResult = await authService.Register(request);
        if (registerResult.TryGetFault(out var error, out var authTokens))
        {
            return ErrorResponse(error);
        }

        Response.SetAuthTokenCookies(authTokens);

        return Created();
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Refresh()
    {
        if (!Request.TryGetRefreshToken(out var refreshToken))
        {
            Response.RemoveAuthTokenCookies();
            return Unauthorized();
        }

        var refreshResult = await authService.Refresh(refreshToken);
        if (refreshResult.TryGetFault(out var error, out var authTokens))
        {
            Response.RemoveAuthTokenCookies();
            return ErrorResponse(error);
        }

        Response.SetAuthTokenCookies(authTokens);

        return Ok();
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Logout()
    {
        if (Request.TryGetRefreshToken(out var refreshToken))
        {
            await authService.Logout(refreshToken);
        }

        Response.RemoveAuthTokenCookies();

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
            IAuthService.AuthError.PrivacyPolicyNotAccepted => apiErrorFactory.BadRequest(error),
            IAuthService.AuthError.SameEmailAlreadyExists => apiErrorFactory.Conflict(error),
            IAuthService.AuthError.InvalidRefreshToken => apiErrorFactory.Unauthorized(error),
            _ => apiErrorFactory.ServerError(error)
        };
    }
}