using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Studio.Models.Questions;
using MusicJam.Studio.Services.Questions.RequestedItemsService;
using Shared.Auth;

namespace MusicJam.Studio.Controllers.Questions;

/// <summary>
/// Контроллер для работы с вариантами для поля "Что назвать?" в вопросах
/// </summary>
[ApiController]
[Route("/api/requested-items")]
[Authorize(AuthenticationSchemes = AuthConstants.DefaultAuthorizationScheme)]
public class RequestedItemsController(IRequestedItemsService requestedItemsService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RequestedItem[]>> GetRequestedItems()
    {
        var userId = User.GetUserIdOrThrow();
        return await requestedItemsService.GetRequestedItems(userId);
    }

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RequestedItem[]>> UpsertRequestedItems(RequestedItem[] requestedItems)
    {
        var userId = User.GetUserIdOrThrow();
        return await requestedItemsService.UpsertRequestedItems(userId, requestedItems);
    }
}
