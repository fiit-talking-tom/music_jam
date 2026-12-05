namespace MusicJam.Runtime.Models;

public record Binding
{
    public Guid SessionId { get; set; }

    public Guid GameId { get; set; }

    public Role Role { get; set; }

    // не null - когда Player
    public string? TeamName { get; set; }

    // не null - когда Player
    public Guid? TeamId { get; set; }

    public HashSet<string> Connections { get; set; } = [];

    // не null - когда Host
    public Guid? UserId { get; set; }
}
