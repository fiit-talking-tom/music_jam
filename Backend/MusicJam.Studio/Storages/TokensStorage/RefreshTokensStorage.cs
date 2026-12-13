using Microsoft.EntityFrameworkCore;
using MusicJam.Studio.Infrastructure.Data;
using MusicJam.Studio.Infrastructure.Entities;

namespace MusicJam.Studio.Storages.TokensStorage;

internal class RefreshTokensStorage(AppDbContext db) : ITokensStorage
{
    public async Task SaveTokenHash(string tokenHash, DateTime expiresAt, Guid userId)
    {
        db.Tokens.Add(new Token
        {
            Hash = tokenHash,
            UserId = userId,
            ExpiresAt = expiresAt
        });

        await db.SaveChangesAsync();
    }

    public async Task<Guid?> ConsumeTokenAsync(string tokenHash)
    {
        var token = await db.Tokens.FirstOrDefaultAsync(t => t.Hash == tokenHash);
        if (token is null)
        {
            return null;
        }

        db.Tokens.Remove(token);
        await db.SaveChangesAsync();

        if (token.ExpiresAt <= DateTime.UtcNow)
        {
            return null;
        }

        return token.UserId;
    }
}