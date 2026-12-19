using MusicJam.Studio.Models.Questions;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

public interface IRequestedItemsService
{
    public RequestedItem[] GetRequestedItems();

    public RequestedItem[] UpsertRequestedItems();
}
