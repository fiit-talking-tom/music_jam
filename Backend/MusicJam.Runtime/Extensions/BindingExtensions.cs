using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Extensions;

public static class BindingExtensions
{
    public static bool IsHost(this Binding binding) => binding.Role == Role.Host;

    public static bool IsViewer(this Binding binding) => binding.Role == Role.Viewer;

    public static bool IsPlayer(this Binding binding) => binding.Role == Role.Player;
}
