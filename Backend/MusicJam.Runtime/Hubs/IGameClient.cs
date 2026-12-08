using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses;
using MusicJam.Runtime.Responses.ProcessGame;

namespace MusicJam.Runtime.Hubs;

public interface IGameClient
{
    Task RoomState(IReadOnlyList<Team> teams);
    Task TeamJoined(Team team);
    Task TeamLeft(Guid teamId);
    Task TeamUpdated(Team team);

    Task Reject(RejectResponse rejectResponse);

    Task StartRound(StartRoundResponse startRoundResponse);

    Task Accept(AcceptResponse acceptResponse);
    
    Task AskAnswer(AskAnswerResponse askAnswerResponse);

    
    Task Answer(AnswerResponse answerResponse);
    Task EditScorePlayer(EditScoreResponse editScoreResponse);

    Task CloseQuestion(CloseResponse closeResponse);
    
    Task CloseGame(CloseGameResponse closeGameResponse);
    
    Task ReleaseAnswer(ReleaseResponse releaseResponse);


    Task Kicked();
}
