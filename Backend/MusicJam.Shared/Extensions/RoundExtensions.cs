using Shared.CommonModels.Packs;
using Shared.Responses;

namespace Shared.Extensions;

public static class RoundExtensions
{
    public static RoundResponse ToResponse(this Round round)
    {
        var field = round.Field ?? [];
        var categories = (round.Categories ?? [])
            .Concat(field.Keys)
            .Distinct()
            .ToList();
        
        var costs = field.Values
            .SelectMany(row => row.Keys)
            .Distinct()
            .Order()
            .ToList();

        return new RoundResponse
        {
            Name = round.Name,
            Categories = categories,
            Costs = costs,
            Questions = categories
                .Select(category => costs
                    .Select(cost =>
                    {
                        Question? question = null;
                        if (field.TryGetValue(category, out var row))
                            row.TryGetValue(cost, out question);
                        return new QuestionCellResponse
                        {
                            QuestionId = question?.Id,
                            Category = category,
                            Cost = cost,
                            CorrectAnswer = question?.CorrectAnswer,
                        };
                    })
                    .ToList())
                .ToList()
        };
    }
    
    public static RoundResponse ToResponseWithoutAnswers(this Round round)
    {
        var field = round.Field ?? [];
        var categories = (round.Categories ?? [])
            .Concat(field.Keys)
            .Distinct()
            .ToList();
        
        var costs = field.Values
            .SelectMany(row => row.Keys)
            .Distinct()
            .Order()
            .ToList();

        return new RoundResponse
        {
            Name = round.Name,
            Categories = categories,
            Costs = costs,
            Questions = categories
                .Select(category => costs
                    .Select(cost =>
                    {
                        Question? question = null;
                        if (field.TryGetValue(category, out var row))
                            row.TryGetValue(cost, out question);
                        return new QuestionCellResponse
                        {
                            QuestionId = question?.Id,
                            Category = category,
                            Cost = cost,
                            CorrectAnswer = null,
                        };
                    })
                    .ToList())
                .ToList()
        };
    }
    
    public static RoundResponse ToState(this Round round, List<Dictionary<string, Dictionary<int, bool>>> fieldState, int roundIdx)
    {
        var field = round.Field ?? [];
        var categories = (round.Categories ?? [])
            .Concat(field.Keys)
            .Distinct()
            .ToList();
        
        var costs = field.Values
            .SelectMany(row => row.Keys)
            .Distinct()
            .Order()
            .ToList();

        
        return new RoundResponse
        {
            Categories = categories,
            Costs = costs,
            Questions = categories
                .Select(category => costs
                    .Select(cost =>
                    {
                        Question? question = null;
                        if (field.TryGetValue(category, out var row))
                            row.TryGetValue(cost, out question);
                        return new QuestionCellResponse
                        {
                            QuestionId = question?.Id,
                            Category = category,
                            Cost = cost,
                            State = fieldState[roundIdx][category][cost],
                            CorrectAnswer = fieldState[roundIdx][category][cost] ? question?.CorrectAnswer : null,
                        };
                    })
                    .ToList())
                .ToList()
        };
    }
}
