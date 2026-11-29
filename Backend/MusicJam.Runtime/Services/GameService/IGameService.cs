using MusicJam.Runtime.Models;
using Shared;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Services.GameService;

public interface IGameService
{
    
    public enum GameError
    {
        GameNotFound,
    }
    
    public Task<Result<Game, GameError>> Create(Guid hostId, Guid packId);
    
    public Task<Result<Game, GameError>> Get(Guid gameId);
    
    public Task<Result<List<string>, GameError>> GetRounds(Guid gameId);


    public Task<Result<bool, GameError>> GetRoundState(Guid gameId, int roundId);
}
