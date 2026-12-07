namespace MusicJam.Studio.Responses.Users;

public class CurrentUserResponse
{
    public Guid UserId { get; set; }

    public string Username { get; set; }

    public string Email { get; set; }
}
