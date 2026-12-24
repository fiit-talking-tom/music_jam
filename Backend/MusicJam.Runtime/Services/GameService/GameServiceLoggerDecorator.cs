using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.Games;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.HubService;
using Shared;
using Shared.Responses;

namespace MusicJam.Runtime.Services.GameService;

public class GameServiceLoggerDecorator(
    IGameService gameService,
    ILogger<GameService> logger)
    : IGameService
{
    public async Task<Result<Game, IHubService.HubError>> Create(Guid hostId, Binding? binding, Guid packId)
    {
        logger.LogInformation(
            "Starting new game creation. HostId: {HostId}, PackId: {PackId}",
            hostId,
            packId);

        var result = await gameService.Create(hostId, binding, packId);
        if (result.TryGetFault(out var error, out var game))
        {
            logger.LogWarning(
                "Failed to create a new game. HostId: {HostId}, Error: {Error}",
                hostId,
                error);

            return error;
        }

        logger.LogInformation(
            "New game created successfully. GameId: {GameId}, HostId: {HostId}, PackId: {PackId}",
            game.GameId,
            hostId,
            packId);

        return game;
    }

    public async Task<Result<Game, IHubService.HubError>> Get(Guid gameId)
    {
        logger.LogInformation(
            "Getting game. GameId: {gameId}",
            gameId);
        var result = await gameService.Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            logger.LogWarning(
                "Failed to get game. GameId: {gameId}, Error: {Error}",
                gameId,
                error);
            return error;
        }

        logger.LogInformation(
            "Game got successfully. GameId: {gameId}",
            game.GameId);

        return game;
    }

    public async Task<Result<ActiveGameInfo?, IHubService.HubError>> GetActiveGameInfo(Binding? binding)
    {
        logger.LogInformation("Getting active game info");

        var result = await gameService.GetActiveGameInfo(binding);
        if (result.TryGetFault(out var error, out var activeGameInfo))
        {
            logger.LogWarning(
                "Failed to get active game info. Error: {Error}",
                error);

            return error;
        }

        if (activeGameInfo is null)
        {
            logger.LogInformation("No active game");
        }
        else
        {
            logger.LogInformation(
                "Active game info got successfully. GameId: {GameId}, PackId: {PackId}, Status: {Status}",
                activeGameInfo.GameId,
                activeGameInfo.PackId,
                activeGameInfo.GameStatus);
        }

        return activeGameInfo;
    }

    public async Task<Result<List<string>, IHubService.HubError>> GetRounds(Guid gameId)
    {
        logger.LogInformation(
            "Getting rounds names. GameId: {gameId}",
            gameId);

        var result = await gameService.GetRounds(gameId);
        if (result.TryGetFault(out var error, out var state))
        {
            logger.LogWarning(
                "Failed to get rounds names. GameId: {gameId} with Error: {Error}",
                gameId,
                error);
            return error;
        }

        logger.LogInformation(
            "Round names got successfully. GameId: {gameId}",
            gameId);

        return state;
    }

    public async Task<Result<CheckStateResponse, IHubService.HubError>> GetState(Guid gameId)
    {
        logger.LogInformation(
            "Getting rounds state. GameId: {gameId}",
            gameId);

        var result = await gameService.GetState(gameId);
        if (result.TryGetFault(out var error, out var state))
        {
            logger.LogWarning(
                "Failed to get rounds states. GameId: {gameId} with Error: {Error}",
                gameId,
                error);
            return error;
        }

        logger.LogInformation(
            "Round states got successfully. GameId: {gameId}",
            gameId);

        return state;
    }

    public Task<Result<ActiveCellResponse?, IHubService.HubError>> GetActiveCell(Guid gameId)
    {
        return gameService.GetActiveCell(gameId);
    }

    public async Task<Result<List<string>, IHubService.HubError>> GetLogs(Guid gameId)
    {
        logger.LogInformation(
            "Getting rounds logs. GameId: {gameId}",
            gameId);

        var result = await gameService.GetLogs(gameId);
        if (result.TryGetFault(out var error, out var state))
        {
            logger.LogWarning(
                "Failed to get rounds logs. GameId: {gameId} with Error: {Error}",
                gameId,
                error);
            return error;
        }

        logger.LogInformation(
            "Round logs got successfully. GameId: {gameId}",
            gameId);

        return state;
    }

    public async Task<Result<EditPackResponse, IHubService.HubError>> GetPack(Guid gameId)
    {
        logger.LogInformation(
            "Getting pack without answers. GameId: {gameId}",
            gameId);

        var result = await gameService.GetPack(gameId);
        if (result.TryGetFault(out var error, out var state))
        {
            logger.LogWarning(
                "Failed to get pack without answers. GameId: {gameId} with Error: {Error}",
                gameId,
                error);
            return error;
        }

        logger.LogInformation(
            "Pack without answers got successfully. GameId: {gameId}",
            gameId);

        return state;
    }

    public async Task<Result<CloseGameResponse, IHubService.HubError>> Close(Guid gameId)
    {
        logger.LogInformation(
            "Close question. GameId: {gameId}",
            gameId);

        var result = await gameService.Close(gameId);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to close question. GameId: {gameId} with error = {StatusCode}",
                gameId,
                error);

            return error;
        }

        logger.LogInformation(
            "Successfully closed question. GameId: {gameId}",
            gameId);

        return response;
    }
}
