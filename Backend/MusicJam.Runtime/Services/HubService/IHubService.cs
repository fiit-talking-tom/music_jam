namespace MusicJam.Runtime.Services.HubService;

public interface IHubService
{
    public enum HubError
    {
        GameNotFound,
        RoundNotFound,
        TeamNotFound,
        QuestionNotFound,
        AlreadyInRoom,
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