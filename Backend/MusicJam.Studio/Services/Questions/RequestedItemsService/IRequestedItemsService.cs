using MusicJam.Studio.Models.Questions;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

public interface IRequestedItemsService
{
    public Task<RequestedItem[]> GetRequestedItems();

    public Task<RequestedItem[]> UpsertRequestedItems();
}
