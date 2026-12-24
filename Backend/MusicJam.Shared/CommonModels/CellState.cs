namespace Shared.CommonModels;

// Пришлось перенести модель сюда, потому что произошла протечка абстракции
// и ее полный рефакторинг сильно растянет текущую задачу
public enum CellState
{
    NotPlayed,
    Playing,
    TeamResponding,
    ReleasingAnswer,
    Played,
}
