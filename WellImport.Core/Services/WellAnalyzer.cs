using WellImport.Core.Models;

namespace WellImport.Core.Services;

/// <summary>
/// Вычисляет сводную статистику по каждой скважине на основе её валидных интервалов
/// </summary>
public static class WellAnalyzer
{
    public static IReadOnlyList<WellSummary> Summarize(IEnumerable<Well> wells) =>
        wells.Select(Summarize).ToList();

    public static WellSummary Summarize(Well well)
    {
        var intervals = well.Intervals;

        if (intervals.Count == 0)
        {
            return new WellSummary
            {
                WellId = well.WellId,
                X = well.X,
                Y = well.Y,
                TotalDepth = 0,
                IntervalCount = 0,
                WeightedAvgPorosity = 0,
                DominantRock = "Н/Д"
            };
        }

        var totalDepth = intervals.Max(i => i.DepthTo);
        var totalThickness = intervals.Sum(i => i.Thickness);

        // Средняя пористость, взвешенная по мощности интервалов
        var weightedPorosity = totalThickness > 0
            ? intervals.Sum(i => i.Porosity * i.Thickness) / totalThickness
            : 0;

        // Порода с наибольшей суммарной мощностью
        var dominantRock = intervals
            .GroupBy(i => i.Rock, StringComparer.OrdinalIgnoreCase)
            .Select(g => (Rock: g.Key, TotalThickness: g.Sum(i => i.Thickness)))
            .OrderByDescending(x => x.TotalThickness)
            .First()
            .Rock;

        return new WellSummary
        {
            WellId = well.WellId,
            X = well.X,
            Y = well.Y,
            TotalDepth = totalDepth,
            IntervalCount = intervals.Count,
            WeightedAvgPorosity = weightedPorosity,
            DominantRock = dominantRock
        };
    }
}