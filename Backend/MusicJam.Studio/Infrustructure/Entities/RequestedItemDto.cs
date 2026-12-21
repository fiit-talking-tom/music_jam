using MusicJam.Studio.Infrastructure.Entities;

namespace MusicJam.Studio.Infrustructure.Entities;

public class RequestedItemDto : Entity
{
    public string Value { get; set; }

    public Guid UserId { get; set; }
}
