using MusicJam.Runtime.Models;
using MusicJam.Runtime.Services.HubService;
using Shared;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Services.GameService;

public interface IGameService
{
    
    public Task<Result<Game, IHubService.HubError>> Create(Guid hostId, Guid packId);
    
    public Task<Result<Game, IHubService.HubError>> Get(Guid gameId);
    
    public Task<Result<List<string>, IHubService.HubError>> GetRounds(Guid gameId);
}
