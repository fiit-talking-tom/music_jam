namespace MusicJam.Studio.Storages.TokensStorage;

public interface ITokensStorage
{
    Task SaveTokenHash(string tokenHash, DateTime expiresAt, Guid userId);

    Task<Guid?> ConsumeTokenAsync(string tokenHash);
}