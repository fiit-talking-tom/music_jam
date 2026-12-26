namespace MusicJam.Runtime.Services.HubService;

public interface IHubService
{
    public enum HubError
    {
        GameNotFound,
        RoundNotFound,
        TeamNotFound,
        QuestionNotFound,
        AlreadyInAnotherRoom,
        GameAlreadyCreated,
        ConflictOfRole,
        NotHost,
        GameAlreadyStarted,
        NotYourTeam,
        EmptyName,
        LongName,
        NameTaken,
        InvalidRole,
        PackNotFound,
        QuestionAlreadyPlayed,
        Forbidden,
        BindingNotFound,
        YouHaveAlreadyTried,
        CellNotAvailable // общая ошибка для действий с вопросом в неподходящем состоянии
    }
}
