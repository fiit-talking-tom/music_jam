using MusicJam.Studio.Responses.Packs;
using Shared.CommonModels.Packs;
using Shared.Extensions;
using Shared.Responses;

namespace MusicJam.Studio.Extensions;

public static class PackExtensions
{
    public static ShortPackResponse ToShortResponse(this Pack pack)
    {
        return new ShortPackResponse
        {
            PackId = pack.Id,
            Name = pack.Name
        };
    }

    public static PackCardResponse ToCardResponse(this Pack pack)
    {
        return new PackCardResponse
        {
            PackId = pack.Id,
            Name = pack.Name,
            CreatedAtUtc = pack.CreatedAtUtc.ToString(),
            UpdatedAtUtc = pack.UpdatedAtUtc.ToString()
        };
    }

    public static EditPackResponse ToEditResponse(this Pack pack)
    {
        return new EditPackResponse
        {
            PackId = pack.Id,
            Name = pack.Name,
            Rounds = pack.Rounds.Select(x => x.ToResponse()).ToList()
        };
    }
    
    public static EditPackResponse ToEditResponseWithoutAnswers(this Pack pack)
    {
        return new EditPackResponse
        {
            PackId = pack.Id,
            Name = pack.Name,
            Rounds = pack.Rounds.Select(x => x.ToResponseWithoutAnswers()).ToList()
        };
    }
}
