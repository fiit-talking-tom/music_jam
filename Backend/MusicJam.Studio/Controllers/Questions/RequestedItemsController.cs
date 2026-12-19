using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Studio.Models.Questions;
using Shared.Auth;

namespace MusicJam.Studio.Controllers.Questions;

/// <summary>
/// Контроллер для работы с вариантами для поля "Что назвать?" в вопросах
/// </summary>
[ApiController]
[Route("/api/requested-items")]
[Authorize(AuthenticationSchemes = AuthConstants.DefaultAuthorizationScheme)]
public class RequestedItemsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public static ActionResult<RequestedItem[]> GetRequestedItems()
    {
        throw new NotImplementedException();
    }

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public static ActionResult<RequestedItem[]> UpsertRequestedItems()
    {
        throw new NotImplementedException();
    }
}
