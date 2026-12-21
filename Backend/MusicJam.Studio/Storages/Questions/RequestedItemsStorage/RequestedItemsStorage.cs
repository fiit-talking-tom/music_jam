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

        var userId = requestedItems[0].UserId;

        var existingValues =
            (await db.RequestedItems
                .Where(item => item.UserId == userId)
                .Select(item => item.Value)
                .ToListAsync())
            .ToHashSet();

        var newItems = requestedItems
            .Where(item => !existingValues.Contains(item.Value))
            .DistinctBy(item => item.Value)
            .ToArray();

        if (newItems.Length == 0)
        {
            return;
        }

        db.RequestedItems.AddRange(newItems);
        await db.SaveChangesAsync();
    }
}
