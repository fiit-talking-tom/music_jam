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
        TeamBindingNotFound,
        YouHaveAlreadyTried
    }
}