using System.Collections.Concurrent;
using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Storages.GameStorage;

public sealed class GameStorage : IGameStorage
{
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public Task<bool> Add(Game game)
    {
        var added = _games.TryAdd(game.GameId, game);

        Console.WriteLine(
            $"[GameStorage] ADD | Process: {Environment.ProcessId} | " +
            $"GameId: {game.GameId} | Added: {added} | Count: {_games.Count}");

        return Task.FromResult(added);
    }

    public Task<Game?> Get(Guid gameId)
    {
        var game = _games.GetValueOrDefault(gameId);

        Console.WriteLine(
            $"[GameStorage] GET | Process: {Environment.ProcessId} | " +
            $"GameId: {gameId} | Found: {game is not null} | Count: {_games.Count}");

        return Task.FromResult(game);
    }
}
