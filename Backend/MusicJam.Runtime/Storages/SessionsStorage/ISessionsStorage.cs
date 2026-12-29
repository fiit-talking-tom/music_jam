namespace MusicJam.Runtime.Storages.SessionsStorage;

public interface ISessionsStorage
{
    public Task<Guid?> GetSessionId(Guid userId);

    public Task<Guid> AddOrUpdate(Guid userId, Guid sessionId);
}
