using MusicJam.Studio.Models.Questions;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

public interface IRequestedItemsService
{
    public Task<RequestedItem[]> GetRequestedItems(Guid userId);

    public Task<RequestedItem[]> UpsertRequestedItems(Guid userId, RequestedItem[] requestedItems);
}
