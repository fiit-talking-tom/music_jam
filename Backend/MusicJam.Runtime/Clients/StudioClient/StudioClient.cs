using System.Net;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Clients.StudioClient;

public sealed class StudioClient(HttpClient httpClient) : IStudioClient
{
    public async Task<Pack?> GetPack(Guid packId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"api/packs/{packId}", cancellationToken);

        if (response.StatusCode is HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Pack>(cancellationToken);
    }
}
