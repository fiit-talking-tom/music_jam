using Microsoft.EntityFrameworkCore;
using MusicJam.Studio.Infrastructure.Data;
using MusicJam.Studio.Models.Agreements;

namespace MusicJam.Studio.Storages.AgreementsStorage;

internal class AgreementsStorage(AppDbContext db) : IAgreementsStorage
{
    public async Task<Agreement?> GetLatestByType(AgreementType type)
    {
        return await db.Agreements
            .Where(a => a.Type == type)
            .OrderByDescending(a => a.PublishedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<UserAgreementAcceptance> SaveUserAgreementAcceptance(UserAgreementAcceptance acceptance)
    {
        await db.UserAgreementAcceptances.AddAsync(acceptance);
        await db.SaveChangesAsync();

        return acceptance;
    }

    public async Task<UserAgreementAcceptance[]> GetUserAgreementAcceptances(Guid userId)
    {
        return await db.UserAgreementAcceptances
            .Where(a => a.UserId == userId)
            .ToArrayAsync();
    }
}
