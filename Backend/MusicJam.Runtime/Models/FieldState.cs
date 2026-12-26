using MusicJam.Runtime.Responses.ProcessGame;
using Shared.CommonModels;
using Shared.CommonModels.Packs;

namespace MusicJam.Runtime.Models;

public class FieldState
{
    private readonly List<Dictionary<string, Dictionary<int, CellState>>> _state;

    private Cell? _activeCell;

    public FieldState(Pack pack)
    {
        _activeCell = null;
        _state = pack.Rounds
            .Select(round => round.Field.ToDictionary(
                category => category.Key,
                category => category.Value.ToDictionary(
                    question => question.Key,
                    _ => CellState.NotPlayed)))
            .ToList();
    }

    public ActiveCellResponse? GetActiveCellWithState()
    {
        return _activeCell is not null
            ? new ActiveCellResponse(_activeCell, GetCellState(_activeCell))
            : null;
    }

    public void SetCellNotPlayedState(Cell cell) => SetCellState(cell, CellState.NotPlayed);

    public bool TrySetCellPlayingState(Cell cell)
    {
        if (_activeCell is null || (_activeCell == cell && IsCellTeamResponding(cell)))
        {
            SetCellState(cell, CellState.Playing);
            _activeCell = cell;
            return true;
        }

        return false;
    }

    public bool TrySetCellTeamRespondingState(Cell cell)
    {
        if (_activeCell == cell && IsCellPlaying(cell))
        {
            SetCellState(cell, CellState.TeamResponding);
            return true;
        }

        return false;
    }

    public bool TrySetCellReleasingAnswerState(Cell cell)
    {
        if (_activeCell == cell && (IsCellPlaying(cell) || IsCellTeamResponding(cell)))
        {
            SetCellState(cell, CellState.ReleasingAnswer);
            return true;
        }

        return false;
    }

    public bool TrySetCellPlayedState(Cell cell)
    {
        if (_activeCell == cell && IsCellReleasingAnswer(cell))
        {
            SetCellState(cell, CellState.Played);
            _activeCell = null;
            return true;
        }

        return false;
    }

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
