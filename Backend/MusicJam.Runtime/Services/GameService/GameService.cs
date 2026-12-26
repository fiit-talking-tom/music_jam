using MusicJam.Runtime.Clients.StudioClient;
using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.Games;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.HubService;
using MusicJam.Runtime.Services.InvitesService;
using MusicJam.Runtime.Storages.BindingsStorage;
using MusicJam.Runtime.Storages.GameStorage;
using Shared;
using Shared.CommonModels.Packs;
using Shared.Extensions;
using Shared.Responses;
using Game = MusicJam.Runtime.Models.Game;

namespace MusicJam.Runtime.Services.GameService;

public class GameService(
    IStudioClient studioClient,
    IGameStorage gameStorage,
    IInvitesService invitesService,
    IBindingsStorage bindingsStorage) : IGameService
{
    public async Task<Result<Game, IHubService.HubError>> Create(Guid hostId, Binding? binding, Guid packId)
    {
        var ensureResult = await EnsureCanCreateGame(binding, packId);
        if (ensureResult.TryGetFault(out var ensureError))
        {
            return ensureError;
        }

        var pack = await studioClient.GetPack(packId);
        if (pack is null)
        {
            return IHubService.HubError.PackNotFound;
        }

        var gameId = Guid.NewGuid();
        var invite = await invitesService.CreateInvite(gameId);

        var newGame = new Game
        {
            GameId = gameId,
            HostId = hostId,
            Pack = pack,
            Invite = invite,
            FieldState = new FieldState(pack)
        };

        await gameStorage.Add(newGame);

        return newGame;
    }

    public async Task<Result<Game, IHubService.HubError>> Get(Guid gameId)
    {
        var game = await gameStorage.Get(gameId);
        if (game is null)
        {
            return IHubService.HubError.GameNotFound;
        }

        return game;
    }

    public async Task<Result<ActiveGameInfo?, IHubService.HubError>> GetActiveGameInfo(Binding? binding)
    {
        if (binding is null)
        {
            return Result<ActiveGameInfo?, IHubService.HubError>.Success(null);
        }

        var game = await gameStorage.Get(binding.GameId);
        if (game is null)
        {
            // если биндинг есть, но такой игры нет - странный кейс, лучше удалить биндинг
            await bindingsStorage.DeleteBinding(binding.SessionId);

            return Result<ActiveGameInfo?, IHubService.HubError>.Success(null);
        }

        return new ActiveGameInfo
        {
            GameId = game.GameId,
            PackId = game.Pack.Id,
            GameStatus = game.Status
        };
    }

    public async Task<Result<List<string>, IHubService.HubError>> GetRounds(Guid gameId)
    {
        var game = await gameStorage.Get(gameId);
        if (game is null)
        {
            return IHubService.HubError.GameNotFound;
        }

        return game.Pack.Rounds
            .Select(x => x.Name)
            .ToList();
    }

    public async Task<Result<CheckStateResponse, IHubService.HubError>> GetState(Guid gameId)
    {
        var result = await Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IHubService.HubError.GameNotFound;
        }

        var response = new CheckStateResponse
        {
            Blocked = game.Blocked,
            PlayedRounds = game.Pack.Rounds
                .Select((x, i) => new { Round = x, Index = i })
                .Where(x => x.Round.State)
                .Select(x => x.Index)
                .ToList(),
            Rounds = game.Pack.Rounds
                .Select((x, i) => ConvertToRoundResponse(x, game.FieldState, i))
                .ToList()
        };
        return response;
    }

    public async Task<Result<ActiveCellResponse?, IHubService.HubError>> GetActiveCell(Guid gameId)
    {
        var result = await Get(gameId);
        if (result.TryGetFault(out _, out var game))
        {
            return IHubService.HubError.GameNotFound;
        }

        return game.FieldState.GetActiveCellWithState();
    }

    public async Task<Result<List<string>, IHubService.HubError>> GetLogs(Guid gameId)
    {
        var result = await Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IHubService.HubError.GameNotFound;
        }

        return game.Logs.Logs;
    }

    public async Task<Result<EditPackResponse, IHubService.HubError>> GetPack(Guid gameId)
    {
        var result = await Get(gameId);
        if (result.TryGetFault(out var error, out var game))
        {
            return IHubService.HubError.GameNotFound;
        }

        return game.Pack.ToEditResponseWithoutAnswers();
    }

    public async Task<Result<CloseGameResponse, IHubService.HubError>> Close(Guid gameId)
    {
        var game = await gameStorage.Delete(gameId);
        if (game is not null)
        {
            await DeleteAllGameBindings(game);
        }

        return new CloseGameResponse { GameId = gameId };
    }

    private async Task DeleteAllGameBindings(Game game)
    {
        List<Team> teams;
        List<Guid> viewerSessionIds;
        Guid hostSessionId;

        lock (game.Lock)
        {
            teams = game.Teams.Values.ToList();
            viewerSessionIds = game.Viewers.ToList();
            hostSessionId = game.HostSessionId;
        }

        await bindingsStorage.DeleteBindings(viewerSessionIds);
        await bindingsStorage.DeleteBindings(teams.Select(team => team.SessionId));
        await bindingsStorage.DeleteBinding(hostSessionId);
    }

    private async Task<Result<IHubService.HubError>> EnsureCanCreateGame(Binding? binding, Guid packId)
    {
        if (binding is null)
        {
            return Result<IHubService.HubError>.Success();
        }

        var game = await gameStorage.Get(binding.GameId);
        if (game is null)
        {
            // если биндинг есть, но такой игры нет - странный кейс, лучше удалить биндинг
            await bindingsStorage.DeleteBinding(binding.SessionId);

            return Result<IHubService.HubError>.Success();
        }

        if (game.Pack.Id == packId)
        {
            return IHubService.HubError.GameAlreadyCreated;
        }

        return IHubService.HubError.AlreadyInAnotherRoom;
    }

    private static RoundResponse ConvertToRoundResponse(Round round, FieldState fieldState, int roundIdx)
    {
        var field = round.Field ?? [];
        var categories = (round.Categories ?? [])
            .Concat(field.Keys)
            .Distinct()
            .ToList();

        var costs = field.Values
            .SelectMany(row => row.Keys)
            .Distinct()
            .Order()
            .ToList();

        return new RoundResponse
        {
            Categories = categories,
            Costs = costs,
            Questions = categories
                .Select(category => costs
                    .Select(cost =>
                    {
                        Question? question = null;
                        if (field.TryGetValue(category, out var row))
                            row.TryGetValue(cost, out question);

                        var cell = new Cell(roundIdx, category, cost);
                        return new QuestionCellResponse
                        {
                            QuestionId = question?.Id,
                            Category = category,
                            Cost = cost,
                            State = fieldState.GetCellState(cell),
                            CorrectAnswer = fieldState.IsCellAlreadyPlayed(cell) ? question?.CorrectAnswer : null,
                        };
                    })
                    .ToList())
                .ToList()
        };
    }
}
