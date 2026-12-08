using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicJam.Runtime.Extensions;
using MusicJam.Runtime.Requests;
using MusicJam.Runtime.Responses.AddToGame;
using MusicJam.Runtime.Responses.Games;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.HubService;
using MusicJam.Studio.Extensions;
using Shared.Auth;
using Shared.Errors;
using Shared.Extensions;
using Shared.Responses;

namespace MusicJam.Runtime.Controllers;

[ApiController]
[Route("/api/runtime/games")]
public class GamesController(
    IGameService gameService,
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
        var result = await gameService.Create(hostId, request.PackId);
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
            InviteCode = game.Invite.Code,
            InviteLink = game.Invite.Link
        };

        return response;
    }

    [HttpGet("{gameId:guid}/pack")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EditPackResponse>> GetPack([FromRoute] Guid gameId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return ErrorResponse(error);
        }
        return game.Pack.ToEditResponseWithoutAnswers();
    }

    [HttpGet("{gameId:guid}/rounds")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<string>>> GetRounds([FromRoute] Guid gameId)
    {
        var result = await gameService.GetRounds(gameId);
        if (result.TryGetFault(out var error, out var state))
        {
            return ErrorResponse(error);
        }
        return state;
    }

    [HttpGet("{gameId:guid}/teams")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<TeamResponse>>> GetStatistic([FromRoute] Guid gameId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return ErrorResponse(error);
        }

        var response = game.Teams
            .Select(x => new TeamResponse()
            {
                TeamId = x.Key,
                TeamName = x.Value.TeamName,
                Score = x.Value.Score
            })
            .OrderDescending()
            .ToList();
        return response;
    }
    
    [HttpGet("{gameId:guid}/state")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CheckStateResponse>> GetState([FromRoute] Guid gameId)
    {
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return ErrorResponse(error);
        }

        var response = new CheckStateResponse()
        {
            Blocked = game.Blocked,
            PlayedRounds = game.Pack.Rounds
                .Select((x, i) => new {Round = x, Index = i})
                .Where(x => x.Round.State)
                .Select(x => x.Index)
                .ToList(),
            Rounds = game.Pack.Rounds
                .Select((x, i) => new {Round = x, RoundIdx = i})
                .Select(x => x.Round.ToState(game.FieldState, x.RoundIdx))
                .ToList()
        };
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
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return ErrorResponse(error);
        }
        return game.Logs;
    }

    private ActionResult ErrorResponse(IHubService.HubError error)
    {
        return error switch
        {
            IHubService.HubError.GameNotFound => apiErrorFactory.NotFound(error),
            _ => apiErrorFactory.ServerError(error),
        };
    }

   
}
