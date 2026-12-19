using MusicJam.Studio.Infrustructure.Entities;
using MusicJam.Studio.Models.Questions;
using MusicJam.Studio.Storages.Questions.RequestedItemsStorage;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

internal class RequestedItemsService(IRequestedItemsStorage requestedItemsStorage) : IRequestedItemsService
{
    public async Task<RequestedItem[]> GetRequestedItems(Guid userId)
    {
        var items = await requestedItemsStorage.GetRequestedItems(userId);
        return items
            .Select(dto => new RequestedItem { Value = dto.Value })
            .ToArray();
    }

    public async Task<RequestedItem[]> UpsertRequestedItems(Guid userId, RequestedItem[] requestedItems)
    {
        var items = requestedItems
            .Select(item => new RequestedItemDto
            {
                Value = item.Value,
                UserId = userId
            })
            .ToArray();

        await requestedItemsStorage.SaveRequestedItems(items);
        return requestedItems;
    }
}
