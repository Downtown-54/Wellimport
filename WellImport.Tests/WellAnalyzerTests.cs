using WellImport.Core.Models;
using WellImport.Core.Services;
using Xunit;

namespace WellImport.Tests;

public sealed class WellAnalyzerTests
{
    private static Well BuildWell(string id, params (double from, double to, string rock, double porosity)[] intervals)
    {
        var well = new Well { WellId = id, X = 0, Y = 0 };
        foreach (var (from, to, rock, porosity) in intervals)
            well.AddInterval(new Interval { DepthFrom = from, DepthTo = to, Rock = rock, Porosity = porosity });
        return well;
    }

    [Fact]
    public void TotalDepth_IsMaxDepthTo()
    {
        var well = BuildWell("W-1",
            (0, 10, "Sandstone", 0.18),
            (10, 25, "Limestone", 0.07));

        var summary = WellAnalyzer.Summarize(well);

        Assert.Equal(25, summary.TotalDepth);
    }

    [Fact]
    public void IntervalCount_MatchesAddedIntervals()
    {
        var well = BuildWell("W-1",
            (0, 10, "Sandstone", 0.18),
            (10, 25, "Limestone", 0.07));

        var summary = WellAnalyzer.Summarize(well);

        Assert.Equal(2, summary.IntervalCount);
    }

    [Fact]
    public void WeightedAvgPorosity_IsThicknessWeighted()
    {
        // Мощность 10 @ 0.18 и мощность 15 @ 0.07
        // Взвешенная = (10*0.18 + 15*0.07) / 25 = (1.8 + 1.05) / 25 = 0.114
        var well = BuildWell("W-1",
            (0, 10, "Sandstone", 0.18),
            (10, 25, "Limestone", 0.07));

        var summary = WellAnalyzer.Summarize(well);

        Assert.Equal(0.114, summary.WeightedAvgPorosity, precision: 6);
    }

    [Fact]
    public void DominantRock_HasGreatestCumulativeThickness()
    {
        // Sandstone: 10 + 5 = 15; Limestone: 10 → побеждает Sandstone
        var well = BuildWell("W-1",
            (0,  10, "Sandstone", 0.20),
            (10, 20, "Limestone", 0.10),
            (20, 25, "Sandstone", 0.15));

        var summary = WellAnalyzer.Summarize(well);

        Assert.Equal("Sandstone", summary.DominantRock);
    }

    [Fact]
    public void EmptyWell_ReturnsZeroesAndNotAvailableDominantRock()
    {
        var well = new Well { WellId = "W-0", X = 0, Y = 0 };

        var summary = WellAnalyzer.Summarize(well);

        Assert.Equal(0, summary.TotalDepth);
        Assert.Equal(0, summary.IntervalCount);
        Assert.Equal(0, summary.WeightedAvgPorosity);
        Assert.Equal("Н/Д", summary.DominantRock);
    }

    [Fact]
    public void Summarize_MultipleWells_CorrectSummaryCount()
    {
        var wells = new[]
        {
            BuildWell("W-1", (0, 10, "Shale", 0.05)),
            BuildWell("W-2", (0, 20, "Sandstone", 0.20))
        };

        var summaries = WellAnalyzer.Summarize(wells);

        Assert.Equal(2, summaries.Count);
    }
}
