using MusicJam.Runtime.Models;

namespace MusicJam.Runtime.Hubs;

public interface IGameClient
{
    Task RoomState(IReadOnlyList<Team> teams);
    Task TeamJoined(Team team);
    Task TeamLeft(Guid teamId);
    Task TeamUpdated(Team team);

    Task Reject(Guid teamId);

    Task StartRound(Guid gameId, int roundIdx = 0);

    Task Accept(int cost, string category, string requested, string correctAnswer);
    
    Task Answer(Guid teamId, int cost, string category, string requested);
    Task EditScorePlayer(int score);

}
