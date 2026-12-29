using System.Collections.Concurrent;

namespace MusicJam.Runtime.Storages.SessionsStorage;

internal class SessionsStorage : ISessionsStorage
{
    private readonly ConcurrentDictionary<Guid, Guid> _sessions = new();

    public async Task<Guid?> GetSessionId(Guid userId)
    {
        await Task.CompletedTask;
        return _sessions.TryGetValue(userId, out var sessionId) ? sessionId : null;
    }

    public async Task<Guid> AddOrUpdate(Guid userId, Guid sessionId)
    {
        await Task.CompletedTask;
        return _sessions.AddOrUpdate(userId, sessionId, (_, _) => sessionId);
    }
}
