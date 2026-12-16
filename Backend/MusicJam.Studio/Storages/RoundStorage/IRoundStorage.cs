using MusicJam.Studio.Models.Packs;
using Shared.CommonModels.Packs;
using Question = Shared.CommonModels.Packs.Question;

namespace MusicJam.Studio.Storages.RoundStorage;

public interface IRoundStorage
{
    Task<List<Round>> GetByPackId(Guid packId);

    Task<Dictionary<string, Dictionary<int, Question>>> GetRound(Guid roundId);

    Task<(Round, Guid)> Save(Guid packId, int order, Round round);

    Task Delete(Guid roundId);
}
