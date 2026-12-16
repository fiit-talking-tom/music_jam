namespace MusicJam.Studio.Models.Agreements;

public class UserAgreementAcceptance
{
    /// <summary>
    /// Guid записи о принятии соглашения
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Guid пользователя, принявшего соглашение
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Соглашение
    /// </summary>
    public Agreement Agreement { get; set; }

    /// <summary>
    /// Дата и время принятия соглашения
    /// </summary>
    public DateTime AcceptedAt { get; set; }

    /// <summary>
    /// Отозвано ли согласие?
    /// </summary>
    public DateTime? RevokedAt { get; set; }
}
