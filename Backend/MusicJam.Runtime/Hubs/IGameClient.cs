using MusicJam.Runtime.Models;
using MusicJam.Runtime.Responses.ProcessGame;

namespace MusicJam.Runtime.Hubs;

public interface IGameClient
{
    Task RoomState(IReadOnlyList<Team> teams);
    Task TeamJoined(Team team);
    Task TeamLeft(Guid teamId);
    Task Reject(RejectResponse rejectResponse);
    Task StartRound(StartRoundResponse startRoundResponse);
    Task Accept(AcceptResponse acceptResponse);
    Task AskQuestion(AskQuestionResponse askQuestionResponse);
    Task Answer(AnswerResponse answerResponse);
    Task EditScoreTeamPlus(EditScoreResponse editScoreResponse);
    Task CloseQuestion(CloseQuestionResponse closeQuestionResponse);
    Task CloseGame(CloseGameResponse closeGameResponse);
    Task ReleaseAnswer(ReleaseAnswerResponse releaseAnswerResponse);
    Task Kicked();
}
