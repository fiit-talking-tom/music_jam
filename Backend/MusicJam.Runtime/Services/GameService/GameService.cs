using MusicJam.Runtime.Clients.StudioClient;
using MusicJam.Runtime.Services.HubService;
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
    public async Task<Result<Game, IHubService.HubError>> Create(Guid hostId, Guid packId)
    {
        var pack = await studioClient.GetPack(packId);
        if (pack is null)
        {
            return IHubService.HubError.PackNotFound;
        }
        var fieldState = pack.Rounds
            .Select(round => round.Field.ToDictionary(
                category => category.Key,
                category => category.Value.ToDictionary(
                    question => question.Key,
                    question => false)))
            .ToList();
        
        var gameId = Guid.NewGuid();
        var invite = await invitesService.CreateInvite(gameId);
        
        var newGame = new Game
        {
            GameId = gameId,
            HostId = hostId,
            Pack = pack,
            Invite = invite,
            FieldState = fieldState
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

    public async Task<Result<List<string>, IHubService.HubError>> GetRounds(Guid gameId)
    {
        var game = await gameStorage.Get(gameId);

        if (game is null)
        {
            return IHubService.HubError.GameNotFound;
        }
        
        return game.Pack.Rounds
            .Select( x => x.Name)
            .ToList();
    }
}