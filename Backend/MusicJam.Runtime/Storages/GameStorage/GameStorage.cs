using System.Collections.Concurrent;
using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Storages.GameStorage;

public sealed class GameStorage : IGameStorage
{
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public Task<bool> Add(Game game)
    {
        return Task.FromResult(_games.TryAdd(game.GameId, game));
    }

    public Task<Game?> Get(Guid gameId)
    {
        return Task.FromResult(_games.GetValueOrDefault(gameId));
    }

    public async Task<Game?> Delete(Guid gameId)
    {
        await Task.CompletedTask;
        return _games.TryRemove(gameId, out var game) ? game : null;
    }
}
