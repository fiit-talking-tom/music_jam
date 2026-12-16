namespace MusicJam.Studio.Infrastructure.Entities;

public class Token : Entity
{
    public string Hash { get; set; }

    public Guid UserId { get; set; }

    public DateTime ExpiresAt { get; set; }
}