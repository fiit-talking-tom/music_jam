using Shared.CommonModels.Packs;
using Shared.Responses;

namespace Shared.Extensions;

public static class RoundExtensions
{
    public static RoundResponse ToResponse(this Round round, bool showAnswer)
    {
        var categories = GetCategories(round);
        var costs = GetCosts(round);
        return new RoundResponse
        {
            Name = round.Name,
            Categories = categories,
            Costs = costs,
            Questions = categories
                .Select(category => costs
                    .Select(cost =>
                        GetQuestion(round, category, cost, showAnswer))
                    .ToList())
                .ToList()
        };
    }

    private static List<string> GetCategories(Round round)
    {
        var field = round.Field ?? [];
        return (round.Categories ?? [])
            .Concat(field.Keys)
            .Distinct()
            .ToList();
    }

    private static List<int> GetCosts(Round round)
    {
        var field = round.Field ?? [];
        return field.Values
            .SelectMany(row => row.Keys)
            .Distinct()
            .Order()
            .ToList();
    }

    private static QuestionCellResponse GetQuestion(Round round, string category, int cost, bool showAnswer)
    {
        Question? question = null;
        var field = round.Field ?? [];
        if (field.TryGetValue(category, out var row))
            row.TryGetValue(cost, out question);
        return new QuestionCellResponse
        {
            QuestionId = question?.Id,
            Category = category,
            Cost = cost,
            CorrectAnswer = showAnswer ? question?.CorrectAnswer : null,
        };
    }
}
