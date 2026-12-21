using MusicJam.Studio.Infrustructure.Entities;
using MusicJam.Studio.Models.Questions;
using MusicJam.Studio.Storages.Questions.RequestedItemsStorage;
using Shared;

namespace MusicJam.Studio.Services.Questions.RequestedItemsService;

internal class RequestedItemsService(IRequestedItemsStorage requestedItemsStorage) : IRequestedItemsService
{
    private const int MaxLength = 100;

    public async Task<Result<RequestedItem[], IRequestedItemsService.RequestedItemError>> GetRequestedItems(Guid userId)
    {
        var items = await requestedItemsStorage.GetRequestedItems(userId);
        return items
            .Select(dto => new RequestedItem { Value = dto.Value })
            .ToArray();
    }

    public async Task<Result<RequestedItem[], IRequestedItemsService.RequestedItemError>> UpsertRequestedItems(
        Guid userId,
        RequestedItem[] requestedItems)
    {
        var validationResult = Validate(requestedItems);
        if (validationResult.TryGetFault(out var fault))
        {
            return fault;
        }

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

    private static Result<IRequestedItemsService.RequestedItemError> Validate(RequestedItem[] items)
    {
        foreach (var item in items)
        {
            var validationResult = Validate(item);
            if (validationResult.TryGetFault(out var fault))
            {
                return fault;
            }
        }

        return Result<IRequestedItemsService.RequestedItemError>.Success();
    }

    private static Result<IRequestedItemsService.RequestedItemError> Validate(RequestedItem item)
    {
        return item.Value.Length switch
        {
            0 => IRequestedItemsService.RequestedItemError.EmptyValue,
            > MaxLength => IRequestedItemsService.RequestedItemError.TooLong,
            _ => Result<IRequestedItemsService.RequestedItemError>.Success()
        };
    }
}
