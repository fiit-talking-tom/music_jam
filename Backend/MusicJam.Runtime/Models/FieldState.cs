using Shared.CommonModels;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Models;

public class FieldState
{
    private readonly List<Dictionary<string, Dictionary<int, CellState>>> _state;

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

    public void SetCellTeamRespondingState(Cell cell) => SetCellState(cell, CellState.TeamResponding);

    public void SetCellReleasingAnswerState(Cell cell) => SetCellState(cell, CellState.ReleasingAnswer);

    public void SetCellPlayedState(Cell cell) => SetCellState(cell, CellState.Played);

    public bool IsCellNotPlayed(Cell cell) => GetCellState(cell) == CellState.NotPlayed;

    public bool IsCellPlaying(Cell cell) => GetCellState(cell) == CellState.Playing;

    public bool IsCellTeamResponding(Cell cell) => GetCellState(cell) == CellState.TeamResponding;

    public bool IsCellReleasingAnswer(Cell cell) => GetCellState(cell) == CellState.ReleasingAnswer;

    public bool IsCellAlreadyPlayed(Cell cell) => GetCellState(cell) == CellState.Played;

    public CellState GetCellState(Cell cell) => _state[cell.RoundIdx][cell.Category][cell.Cost];

    private void SetCellState(Cell cell, CellState state)
    {
        _state[cell.RoundIdx][cell.Category][cell.Cost] = state;
    }
}
