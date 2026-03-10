using System.Text.Json;
using System.Text.Json.Serialization;
using WellImport.Core.Models;

namespace WellImport.Core.Services;

/// <summary>
/// Экспортирует сводную информацию по скважинам в JSON-файл
/// </summary>
public static class JsonExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task ExportAsync(
        IEnumerable<WellSummary> summaries,
        string outputPath,
        CancellationToken ct = default)
    {
        var payload = summaries.Select(s => new
        {
            s.WellId,
            s.X,
            s.Y,
            s.TotalDepth,
            s.IntervalCount,
            weightedAvgPorosity = Math.Round(s.WeightedAvgPorosity, 4),
            s.DominantRock
        });

        await using var stream = File.Create(outputPath);
        await JsonSerializer.SerializeAsync(stream, payload, Options, ct);
    }
}