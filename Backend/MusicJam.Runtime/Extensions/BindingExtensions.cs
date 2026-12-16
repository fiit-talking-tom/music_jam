using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Extensions;

public static class BindingExtensions
{
    public static bool IsForGame(this Binding binding, Guid gameId)
    {
        return binding.GameId == gameId;
    }

    public static bool IsHost(this Binding binding)
    {
        return binding.Role == Role.Host;
    }

    public static bool IsViewer(this Binding binding)
    {
        return binding.Role == Role.Viewer;
    }

    public static bool IsPlayer(this Binding binding)
    {
        return binding.Role == Role.Player;
    }
}
