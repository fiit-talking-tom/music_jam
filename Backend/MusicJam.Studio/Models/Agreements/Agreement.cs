namespace MusicJam.Studio.Models.Agreements;

public class Agreement
{
    /// <summary>
    /// Guid текущей версии соглашения
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Тип соглашения: пользовательское, о персональных данных и пр.
    /// </summary>
    public AgreementType Type { get; set; }

    /// <summary>
    /// Содержание текущей версии соглашения
    /// </summary>
    public string Content { get; set; }

    /// <summary>
    /// Хэш содержания соглашения
    /// </summary>
    public long Hash { get; set; }

    /// <summary>
    /// Дата и время публикации
    /// </summary>
    public DateTime PublishedAt { get; set; }

    /// <summary>
    /// Актуальна ли? False - есть более свежая версия
    /// </summary>
    public bool IsActive { get; set; }
}
