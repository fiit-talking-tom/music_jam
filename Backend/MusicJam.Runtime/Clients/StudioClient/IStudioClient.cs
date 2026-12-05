using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Clients.StudioClient;

public interface IStudioClient
{
    Task<Pack?> GetPack(Guid packId, CancellationToken cancellationToken = default);
}
