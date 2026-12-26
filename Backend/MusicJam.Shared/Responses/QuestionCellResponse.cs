using Shared.CommonModels;

namespace Shared.Responses;

public class QuestionCellResponse
{
    public Guid? QuestionId { get; set; }

    public string Category { get; set; }

    public int Cost { get; set; }

    public string? CorrectAnswer { get; set; }

    public CellState State { get; set; }
}