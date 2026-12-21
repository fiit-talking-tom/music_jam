using Microsoft.Extensions.Caching.Memory;
using MusicJam.Studio.Models.Questions;
using Shared;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

internal class CachedRequestedItemsService(
    IRequestedItemsService requestedItemsService,
    IMemoryCache cache) : IRequestedItemsService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(15);

    public async Task<Result<RequestedItem[], IRequestedItemsService.RequestedItemError>> GetRequestedItems(Guid userId)
    {
        var cacheKey = GetCacheKey(userId);
        if (cache.TryGetValue(cacheKey, out RequestedItem[]? cachedItems) && cachedItems is not null)
        {
            return cachedItems;
        }

        var result = await requestedItemsService.GetRequestedItems(userId);
        if (result.TryGetValue(out var items, out _))
        {
            cache.Set(cacheKey, items, CacheDuration);
        }

        return result;
    }

    public async Task<Result<RequestedItem[], IRequestedItemsService.RequestedItemError>> UpsertRequestedItems(
        Guid userId,
        RequestedItem[] requestedItems)
    {
        var result = await requestedItemsService.UpsertRequestedItems(userId, requestedItems);
        if (result.TryGetValue(out var items, out _))
        {
            cache.Set(GetCacheKey(userId), items, CacheDuration);
        }

        return result;
    }

    private static string GetCacheKey(Guid userId) => $"requested-items:{userId}";
}
