using MusicJam.Studio.Models.Questions;
using Shared;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

public interface IRequestedItemsService
{
    public enum RequestedItemError
    {
        TooLong,
        EmptyValue
    }

    public Task<Result<RequestedItem[], RequestedItemError>> GetRequestedItems(Guid userId);

    public Task<Result<RequestedItem[], RequestedItemError>> UpsertRequestedItems(
        Guid userId,
        RequestedItem[] requestedItems);
}
