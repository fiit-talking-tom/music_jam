using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Studio.Models.Questions;
using MusicJam.Studio.Services.Questions.RequestedItemsService;
using Shared.Auth;
using Shared.Errors;

namespace MusicJam.Studio.Controllers.Questions;

/// <summary>
/// Контроллер для работы с вариантами для поля "Что назвать?" в вопросах
/// </summary>
[ApiController]
[Route("/api/requested-items")]
[Authorize(AuthenticationSchemes = AuthConstants.DefaultAuthorizationScheme)]
public class RequestedItemsController(
    IRequestedItemsService requestedItemsService,
    IApiErrorFactory<IRequestedItemsService.RequestedItemError> apiErrorFactory) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RequestedItem[]>> GetRequestedItems()
    {
        var userId = User.GetUserIdOrThrow();
        var result = await requestedItemsService.GetRequestedItems(userId);
        if (result.TryGetFault(out var fault, out var items))
        {
            return ErrorResponse(fault);
        }

        return items;
    }

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RequestedItem[]>> UpsertRequestedItems(RequestedItem[] requestedItems)
    {
        var userId = User.GetUserIdOrThrow();
        var result = await requestedItemsService.UpsertRequestedItems(userId, requestedItems);
        if (result.TryGetFault(out var fault, out var items))
        {
            return ErrorResponse(fault);
        }

        return items;
    }

    private ActionResult ErrorResponse(IRequestedItemsService.RequestedItemError error)
    {
        return error switch
        {
            IRequestedItemsService.RequestedItemError.TooLong => apiErrorFactory.BadRequest(error),
            IRequestedItemsService.RequestedItemError.EmptyValue => apiErrorFactory.BadRequest(error),
            _ => apiErrorFactory.ServerError(error)
        };
    }
}
