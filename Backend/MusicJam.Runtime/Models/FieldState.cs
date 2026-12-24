using Shared.CommonModels;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Models;

public class FieldState
{
    private List<Dictionary<string, Dictionary<int, CellState>>> _state { get; set; }

    public FieldState(Pack pack)
    {
        _state = pack.Rounds
            .Select(round => round.Field.ToDictionary(
                category => category.Key,
                category => category.Value.ToDictionary(
                    question => question.Key,
                    _ => CellState.NotPlayed)))
            .ToList();
    }

    public void SetCellNotPlayedState(Cell cell) => SetCellState(cell, CellState.NotPlayed);

    public void SetCellPlayingState(Cell cell) => SetCellState(cell, CellState.Playing);

    public void SetCellReleasingAnswerState(Cell cell) => SetCellState(cell, CellState.ReleasingAnswer);

    public void SetCellPlayedState(Cell cell) => SetCellState(cell, CellState.Played);

    public bool IsCellAlreadyPlayed(Cell cell) => GetCellState(cell) != CellState.NotPlayed;

    private void SetCellState(Cell cell, CellState state)
    {
        _state[cell.RoundIdx][cell.Category][cell.Cost] = state;
    }

    private CellState GetCellState(Cell cell) => _state[cell.RoundIdx][cell.Category][cell.Cost];
}
