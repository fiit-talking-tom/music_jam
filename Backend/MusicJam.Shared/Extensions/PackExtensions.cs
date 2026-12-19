using Shared.CommonModels.Packs;
using Shared.Responses;

namespace Shared.Extensions;

public static class PackExtensions
{
    public static bool IsFull(this Pack pack)
    {
        var isFull = true;
        foreach (var round in pack.Rounds)
        {
            foreach (var category in round.Field.Keys)
            {
                Console.WriteLine(category);
                if (round.Field[category].Values
                    .Any(question => question is null))
                {
                    isFull = false;
                }
            }
        }

        return isFull;
    }

    public static EditPackResponse ToEditResponse(this Pack pack)
    {
        return new EditPackResponse
        {
            PackId = pack.Id,
            Name = pack.Name,
            Rounds = pack.Rounds.Select(x => x.ToResponse(true)).ToList()
        };
    }
    
    public static EditPackResponse ToEditResponseWithoutAnswers(this Pack pack)
    {
        return new EditPackResponse
        {
            PackId = pack.Id,
            Name = pack.Name,
            Rounds = pack.Rounds.Select(x => x.ToResponse(false)).ToList()
        };
    }
}
