using MusicJam.Runtime.Models;
using Shared.CommonModels;

namespace MusicJam.Runtime.Responses.ProcessGame;

public record ActiveCellResponse(Cell Cell, CellState State);
