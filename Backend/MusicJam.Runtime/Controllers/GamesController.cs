using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Requests;
using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Responses.Games;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.HubService;
using MusicJam.Runtime.Services.TeamService;
using Shared.Auth;
using Shared.Errors;
using Shared.Responses;

namespace MusicJam.Runtime.Controllers;

[ApiController]
[Route("/api/runtime/games")]
public class GamesController(
    IGameService gameService,
    ITeamService teamService,
    IApiErrorFactory<IHubService.HubError> apiErrorFactory)
    : ControllerBase
{
    [HttpPost]
    [Authorize(AuthenticationSchemes = AuthConstants.DefaultAuthorizationScheme)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CreateGameResponse>> CreateGame([FromBody] CreateGameRequest request)
    {
        var hostId = User.GetUserIdOrThrow();
        var binding = HttpContext.GetBindingOrDefault();
        var result = await gameService.Create(hostId, binding, request.PackId);
        if (result.TryGetFault(out var error, out var game))
        {
            return ErrorResponse(error);
        }

        return new CreateGameResponse { GameId = game.GameId };
    }

    [HttpGet("{gameId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<GetGameResponse>> GetGame([FromRoute] Guid gameId)
    {
        if (!HttpContext.TryGetBindingByGameId(gameId, out _))
        {
            return ErrorResponse(IHubService.HubError.GameNotFound);
        }

        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return ErrorResponse(error);
        }

        var response = new GetGameResponse
        {
            GameId = game.GameId,
            PackName = game.Pack.Name,
            InviteCode = game.Invite.Code,
            InviteLink = game.Invite.Link
        };

        return response;
    }

    [HttpGet("active")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActiveGameInfo?>> GetActiveGameInfo()
    {
        var binding = HttpContext.GetBindingOrDefault();
        var result = await gameService.GetActiveGameInfo(binding);
        if (result.TryGetFault(out var error, out var activeGameInfo))
        {
            return ErrorResponse(error);
        }

        return activeGameInfo;
    }

    [HttpGet("{gameId:guid}/pack")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EditPackResponse>> GetPack([FromRoute] Guid gameId)
    {
        var hostId = User.GetUserIdOrThrow();
        if (!HttpContext.TryGetBindingByGameId(gameId, out _))
        {
            return ErrorResponse(IHubService.HubError.GameNotFound);
        }

        var result = await gameService.GetPack(gameId);
        if (result.TryGetFault(out var error, out var pack))
        {
            return ErrorResponse(error);
        }

        return pack;
    }

    [HttpGet("{gameId:guid}/rounds")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<string>>> GetRoundsTitles([FromRoute] Guid gameId)
    {
        var result = await gameService.GetRounds(gameId);
        if (result.TryGetFault(out var error, out var state))
        {
            return ErrorResponse(error);
        }

        return state;
    }

    [HttpGet("{gameId:guid}/statistic")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<TeamResponse>>> GetStatistic([FromRoute] Guid gameId)
    {
        if (!HttpContext.TryGetBindingByGameId(gameId, out _))
        {
            return ErrorResponse(IHubService.HubError.GameNotFound);
        }

        var result = await teamService.GetStatistic(gameId);
        if (result.TryGetFault(out var error, out var responses))
        {
            return ErrorResponse(error);
        }

        return responses;
    }

    [HttpGet("{gameId:guid}/state")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CheckStateResponse>> GetState([FromRoute] Guid gameId)
    {
        var result = await gameService.GetState(gameId);
        if (result.TryGetFault(out var error, out var response))
        {
            return ErrorResponse(error);
        }

        return response;
    }

    // в идеале, передавать в State, но из-за протечек абстракций проще сделать так, иначе - сильно сложнее
    [HttpGet("{gameId:guid}/active-cell")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActiveCellResponse?>> GetActiveCell([FromRoute] Guid gameId)
    {
        var result = await gameService.GetActiveCell(gameId);
        if (result.TryGetFault(out var error, out var response))
        {
            return ErrorResponse(error);
        }

        return response;
    }

    [HttpGet("{gameId:guid}/logs")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<string>>> GetLogs([FromRoute] Guid gameId)
    {
        var result = await gameService.GetLogs(gameId);
        if (result.TryGetFault(out var error, out var logs))
        {
            return ErrorResponse(error);
        }

        return logs;
    }

    private ActionResult ErrorResponse(IHubService.HubError error)
    {
        return error switch
        {
            IHubService.HubError.GameNotFound => apiErrorFactory.NotFound(error),
            IHubService.HubError.AlreadyInAnotherRoom => apiErrorFactory.Conflict(error),
            IHubService.HubError.GameAlreadyCreated => apiErrorFactory.Conflict(error),
            _ => apiErrorFactory.ServerError(error)
        };
    }
}
