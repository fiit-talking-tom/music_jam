using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.Games;
using MusicJam.Runtime.Responses.ProcessGame;
using MusicJam.Runtime.Services.HubService;
using Shared;
using Shared.Responses;

namespace MusicJam.Runtime.Services.GameService;

public interface IGameService
{
    public Task<Result<Game, IHubService.HubError>> Create(Guid hostId, Binding? binding, Guid packId);

    public Task<Result<Game, IHubService.HubError>> Get(Guid gameId);

    public Task<Result<ActiveGameInfo?, IHubService.HubError>> GetActiveGameInfo(Binding? binding);

    public Task<Result<List<string>, IHubService.HubError>> GetRounds(Guid gameId);

    public Task<Result<CheckStateResponse, IHubService.HubError>> GetState(Guid gameId);

    public Task<Result<ActiveCellResponse?, IHubService.HubError>> GetActiveCell(Guid gameId);

    public Task<Result<List<string>, IHubService.HubError>> GetLogs(Guid gameId);

    public Task<Result<EditPackResponse, IHubService.HubError>> GetPack(Guid gameId);

    public Task<Result<CloseGameResponse, IHubService.HubError>> Close(Guid gameId);
}
