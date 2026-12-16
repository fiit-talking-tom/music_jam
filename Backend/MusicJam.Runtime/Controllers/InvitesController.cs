using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Services.InvitesService;
using Shared.Errors;

namespace MusicJam.Runtime.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/runtime/invites")]
public class InvitesController(
    IInvitesService invitesService,
    IApiErrorFactory<IInvitesService.InviteError> apiErrorFactory)
    : ControllerBase
{
    private const string JoinGameBaseUrl = "join-game";
    private const string JoinGameByCodeUrl = $"{JoinGameBaseUrl}/by-code";
    private const string JoinGameByLinkUrl = $"{JoinGameBaseUrl}/by-link";

    [HttpGet(JoinGameByCodeUrl)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BackUrlResponse>> JoinGameByCode([FromQuery] string code)
    {
        var binding = HttpContext.GetBindingOrDefault();
        var result = await invitesService.JoinGameByCode(binding, code);
        return result.TryGetFault(out var error, out var waitingRoomUrl)
            ? ErrorResponse(error)
            : new BackUrlResponse { BackUrl = waitingRoomUrl };
    }

    [HttpGet(JoinGameByLinkUrl)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> JoinGameByLink([FromQuery] Guid inviteId)
    {
        var binding = HttpContext.GetBindingOrDefault();
        var result = await invitesService.JoinGameByLink(binding, inviteId);
        return result.TryGetFault(out var error, out var waitingRoomUrl)
            ? ErrorResponse(error)
            : Redirect(waitingRoomUrl);
    }

    private ActionResult ErrorResponse(IInvitesService.InviteError error)
    {
        return error switch
        {
            IInvitesService.InviteError.InviteNotFound => apiErrorFactory.NotFound(error),
            IInvitesService.InviteError.InvalidCode => apiErrorFactory.BadRequest(error),
            IInvitesService.InviteError.InvalidLink => apiErrorFactory.BadRequest(error),
            _ => apiErrorFactory.ServerError(error)
        };
    }
}