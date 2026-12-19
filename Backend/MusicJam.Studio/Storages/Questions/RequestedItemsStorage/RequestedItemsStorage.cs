using Microsoft.EntityFrameworkCore;
using MusicJam.Studio.Infrastructure.Data;
using MusicJam.Studio.Infrustructure.Entities;

namespace MusicJam.Studio.Storages.Questions.RequestedItemsStorage;

internal class RequestedItemsStorage(AppDbContext db) : IRequestedItemsStorage
{
    public async Task<RequestedItemDto[]> GetRequestedItems(Guid userId)
    {
        return await db.RequestedItems
            .Where(item => item.UserId == userId)
            .ToArrayAsync();
    }

    public async Task SaveRequestedItems(RequestedItemDto[] requestedItems)
    {
        if (requestedItems.Length == 0)
        {
            return;
        }

        db.RequestedItems.AddRange(requestedItems);
        await db.SaveChangesAsync();
    }
}
