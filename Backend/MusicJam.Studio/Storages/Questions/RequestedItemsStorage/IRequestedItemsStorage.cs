using MusicJam.Studio.Infrustructure.Entities;

namespace MusicJam.Studio.Storages.Questions.RequestedItemsStorage;

public interface IRequestedItemsStorage
{
    public Task<RequestedItemDto[]> GetRequestedItems(Guid userId);

    public Task SaveRequestedItems(RequestedItemDto[] requestedItems);
}
