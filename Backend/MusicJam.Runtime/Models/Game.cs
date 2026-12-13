using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Models;

public enum GameStatus
{
    Pending,
    InProgress,
    Finished
}

public sealed class Game
{
    public List<Guid> Blocked = new();
    public Guid GameId { get; init; }
    public Guid HostId { get; set; }
    public Guid HostSessionId { get; set; }
    public Pack Pack { get; set; }
    public GameStatus Status { get; set; } = GameStatus.Pending;
    public Log Logs { get; set; } = new();
    public GameInvite Invite { get; set; }
    public object Lock { get; } = new();
    public SemaphoreSlim SyncLock { get; } = new(1, 1);

    public Dictionary<Guid, Team> Teams { get; } = new();

    public List<Guid> Viewers { get; } = new();

    public List<Dictionary<string, Dictionary<int, bool>>> FieldState { get; set; } = new();

    public Team? FindTeamBySession(Guid sessionId)
    {
        lock (Lock)
        {
            return Teams
                .Values
                .FirstOrDefault(team => team.SessionId == sessionId);
        }
    }

    public bool FindViewerBySession(Guid sessionId)
    {
        lock (Lock)
        {
            return Viewers.Contains(sessionId);
        }
    }

    public void InitState(Pack pack)
    {
        FieldState = pack.Rounds
            .Select(round => round.Field.ToDictionary(
                category => category.Key,
                category => category.Value.ToDictionary(
                    question => question.Key,
                    question => false)))
            .ToList();
    }
}