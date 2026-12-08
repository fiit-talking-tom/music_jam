using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.GameService;
using MusicJam.Runtime.Services.HubService;
using Shared;

namespace MusicJam.Runtime.Services.PlayingRoomService;

public class PlayingRoomServiceLoggerDecorator(
    IPlayingRoomService roomService,
    IGameService gameService,
    ILogger<PlayingRoomServiceLoggerDecorator> logger): IPlayingRoomService
{
    public async Task<Result<EditScoreResponse, IHubService.HubError>> EditScore(int score, Guid gameId, Guid teamId)
    {
        logger.LogInformation(
            "Start editing score. GameId: {gameId}, TeamId: {teamId}",
            gameId,
            teamId);
        var result = await roomService.EditScore(score, gameId, teamId);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to edit score. GameId: {gameId}, TeamId: {teamId} with error = {StatusCode}",
                gameId,
                teamId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully edited score. GameId: {gameId}, TeamId: {teamId}",
            gameId,
            teamId);
        return response;
    }

    public async Task<Result<AnswerResponse, IHubService.HubError>> Answer(Guid gameId, Guid teamId, int roundIdx, int cost, string category)
    {
        logger.LogInformation(
            "Start answer score. GameId: {gameId}, TeamId: {teamId}",
            gameId,
            teamId);
        var result = await roomService.Answer(gameId, teamId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to answer. GameId: {gameId}, TeamId: {teamId} with error = {StatusCode}",
                gameId,
                teamId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully answered. GameId: {gameId}, TeamId: {teamId}",
            gameId,
            teamId);
        return response;
    }

    public async Task<Result<AcceptResponse, IHubService.HubError>> Accept(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score)
    {
        logger.LogInformation(
            "Start accept. GameId: {gameId}",
            gameId);
        var result = await roomService.Accept(gameId, teamId, roundIdx, cost, category, score);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to accept. GameId: {gameId} with error = {StatusCode}",
                gameId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully accepted. GameId: {gameId}",
            gameId);
        return response;
    }

    public async Task<Result<RejectResponse, IHubService.HubError>> Reject(Guid gameId, Guid teamId, int roundIdx, int cost, string category,  int score)
    {
        logger.LogInformation(
            "Start reject. GameId: {gameId}",
            gameId);
        var result = await roomService.Reject(gameId, teamId, roundIdx, cost, category, score);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to reject. GameId: {gameId} with error = {StatusCode}",
                gameId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully rejected. GameId: {gameId}",
            gameId);
        return response;
    }

    public async Task<Result<AskAnswerResponse, IHubService.HubError>> AskAnswer(Guid gameId, int roundIdx, int cost, string category)
    {
        logger.LogInformation(
            "Ask Answer round. GameId: {gameId}",
            gameId);
        var result = await roomService.AskAnswer(gameId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to ask answer. GameId: {gameId} with error = {StatusCode}",
                gameId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully askedAnswer round. GameId: {gameId}",
            gameId);
        return response;
    }

    public async Task<Result<ReleaseResponse, IHubService.HubError>> ReleaseAnswer(Guid gameId, int roundIdx, int cost, string category)
    {
        logger.LogInformation(
            "Release answer round. GameId: {gameId}",
            gameId);
        var result = await roomService.ReleaseAnswer(gameId, roundIdx, cost, category);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to release answer. GameId: {gameId} with error = {StatusCode}",
                gameId,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully released answer. GameId: {gameId}",
            gameId);
        return response;
    }

    public async Task<Result<StartRoundResponse, IHubService.HubError>> StartRound(Guid gameId, int roundIdx)
    {
        logger.LogInformation(
            "Start round. GameId: {gameId}, roundIdx: {roundIdx}",
            gameId,
            roundIdx);
        var result = await roomService.StartRound(gameId, roundIdx);
        if (result.TryGetFault(out var error, out var response))
        {
            logger.LogInformation(
                "Failed to start round. GameId: {gameId} , roundIdx: {roundIdx} with error = {StatusCode}",
                gameId,
                roundIdx,
                error);
            return error;
        }
        
        logger.LogInformation(
            "Successfully started round. GameId: {gameId}, roundIdx: {roundIdx}",
            gameId,
            roundIdx);
        return response;
    }

    public async Task<Result<CloseResponse, IHubService.HubError>> CloseQuestion(Guid gameId, int roundIdx, int cost, string category)
    {
        logger.LogInformation(
            "Close question. GameId: {gameId}",
            gameId);
        var result = await roomService.CloseQuestion(gameId, roundIdx, cost, category);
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
    
    public async Task<Result<CloseGameResponse, IHubService.HubError>> CloseGame(Guid gameId)
    {
        logger.LogInformation(
            "Close question. GameId: {gameId}",
            gameId);
        var result = await roomService.CloseGame(gameId);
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