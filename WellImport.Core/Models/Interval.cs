namespace WellImport.Core.Models;

/// <summary>
/// Одиночный интервал глубины в скважине
/// </summary>
public sealed class Interval
{
    public double DepthFrom { get; init; }
    public double DepthTo { get; init; }
    public string Rock { get; init; } = string.Empty;
    public double Porosity { get; init; }

    // Мощность интервала в единицах глубины
    public double Thickness => DepthTo - DepthFrom;
}
