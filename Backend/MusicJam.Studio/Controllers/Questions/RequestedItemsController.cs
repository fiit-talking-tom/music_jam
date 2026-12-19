using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
}
