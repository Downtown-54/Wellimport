namespace WellImport.Core.Models;

/// <summary>
/// Сводная статистика по одной скважине
/// </summary>
public sealed class WellSummary
{
    public string WellId { get; init; } = string.Empty;
    public double X { get; init; }
    public double Y { get; init; }

    // Максимальное значение DepthTo среди всех валидных интервалов
    public double TotalDepth { get; init; }

    // Количество валидных интервалов
    public int IntervalCount { get; init; }

    // Средняя пористость, взвешенная по мощности интервалов
    public double WeightedAvgPorosity { get; init; }

    // Тип породы с наибольшей суммарной мощностью
    public string DominantRock { get; init; } = string.Empty;
}
