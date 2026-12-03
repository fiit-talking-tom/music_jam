using MusicJam.Runtime.Models;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.GameService;

public class GameServiceLoggerDecorator(
    IGameService gameService,
    ILogger<GameService> logger)
    : IGameService
{
    public async Task<Result<Game, IHubService.HubError>> Create(Guid hostId, Guid packId)
    {
        logger.LogInformation(
            "Starting new game creation. HostId: {HostId}, PackId: {PackId}",
            hostId,
            packId);

        var result = await gameService.Create(hostId, packId);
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
}
