using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Responses.AddToGame;

public class CheckRoleResponse
{
    public Role Role { get; set; }
    public Guid? TeamId { get; set; }
    public string? TeamName { get; set; }
}