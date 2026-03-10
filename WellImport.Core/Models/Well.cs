namespace WellImport.Core.Models;

/// <summary>
/// Скважина с пространственными координатами и набором интервалов глубины
/// </summary>
public sealed class Well
{
    public string WellId { get; init; } = string.Empty;
    public double X { get; init; }
    public double Y { get; init; }

    private readonly List<Interval> _intervals = [];
    public IReadOnlyList<Interval> Intervals => _intervals;

    public void AddInterval(Interval interval) => _intervals.Add(interval);
}
