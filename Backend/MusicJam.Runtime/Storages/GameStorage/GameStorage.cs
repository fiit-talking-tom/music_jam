using System.Collections.Concurrent;
using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Storages.GameStorage;

public sealed class GameStorage : IGameStorage
{
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public Task<bool> Add(Game game)
    {
        var added = _games.TryAdd(game.GameId, game);
        return Task.FromResult(added);
    }

    public Task<Game?> Get(Guid gameId)
    {
        var game = _games.GetValueOrDefault(gameId);
        return Task.FromResult(game);
    }

    public Task<Game?> Delete(Guid gameId)
    {
        _games.TryRemove(gameId, out var game);
        return Task.FromResult(game);
    }
}
