using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Models;

public class FieldState
{
    private enum State
    {
        NotPlayed,
        Playing,
        ReleasingAnswer,
        Played,
    }

    private List<Dictionary<string, Dictionary<int, State>>> _state { get; set; }

    public FieldState(Pack pack)
    {
        _state = pack.Rounds
            .Select(round => round.Field.ToDictionary(
                category => category.Key,
                category => category.Value.ToDictionary(
                    question => question.Key,
                    _ => State.NotPlayed)))
            .ToList();
    }

    public void SetCellNotPlayedState(Cell cell) => SetCellState(cell, State.NotPlayed);

    public void SetCellPlayingState(Cell cell) => SetCellState(cell, State.Playing);

    public void SetCellReleasingAnswerState(Cell cell) => SetCellState(cell, State.ReleasingAnswer);

    public void SetCellPlayedState(Cell cell) => SetCellState(cell, State.Played);

    public bool IsCellAlreadyPlayed(Cell cell) => GetCellState(cell) != State.NotPlayed;

    private void SetCellState(Cell cell, State state)
    {
        _state[cell.RoundIdx][cell.Category][cell.Cost] = state;
    }

    private State GetCellState(Cell cell) => _state[cell.RoundIdx][cell.Category][cell.Cost];
}
