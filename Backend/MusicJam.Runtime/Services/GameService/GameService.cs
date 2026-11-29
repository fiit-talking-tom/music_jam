using MusicJam.Runtime.Clients.StudioClient;
using MusicJam.Runtime.Services.InvitesService;
using MusicJam.Runtime.Storages.GameStorage;
using Shared;
using Shared.CommonModels.Packs;
using Game = MusicJam.Runtime.Models.Game;

namespace MusicJam.Runtime.Services.GameService;

public class GameService(
    IStudioClient studioClient,
    IGameStorage gameStorage,
    IInvitesService invitesService) : IGameService
{
    //сюда потом взаимодействия по раундам
    public async Task<Result<Game, IGameService.GameError>> Create(Guid hostId, Guid packId)
    {
        var pack = await studioClient.GetPack(packId);
        if (pack is null)
        {
            return IGameService.GameError.GameNotFound;
        }

        var gameId = Guid.NewGuid();
        var invite = await invitesService.CreateInvite(gameId);

        var newGame = new Game
        {
            GameId = gameId,
            HostId = hostId,
            Pack = pack,
            Invite = invite
        };

        await gameStorage.Add(newGame);

        return newGame;
    }

    public async Task<Result<Game, IGameService.GameError>> Get(Guid gameId)
    {
        var game = await gameStorage.Get(gameId);

        if (game is null)
        {
            return IGameService.GameError.GameNotFound;
        }
        
        return game;
    }

    public async Task<Result<List<string>, IGameService.GameError>> GetRounds(Guid gameId)
    {
        var game = await gameStorage.Get(gameId);

        if (game is null)
        {
            return IGameService.GameError.GameNotFound;
        }
        
        return game.Pack.Rounds
            .Select( x => x.Name)
            .ToList();
    }

    public async Task<Result<bool, IGameService.GameError>> GetRoundState(Guid gameId, int roundId)
    {
        var game = await gameStorage.Get(gameId);

        if (game is null)
        {
            return IGameService.GameError.GameNotFound;
        }

        return game.Pack.Rounds[roundId].State == State.NotPlayed;
    }
}