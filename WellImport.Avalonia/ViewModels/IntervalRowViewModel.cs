using WellImport.Core.Models;

namespace WellImport.Avalonia.ViewModels;

/// <summary>
/// Строка в таблице интервалов для выбранной скважины
/// </summary>
public sealed class IntervalRowViewModel
{
    private readonly Interval _interval;

    public double DepthFrom => _interval.DepthFrom;
    public double DepthTo => _interval.DepthTo;
    public double Thickness => _interval.Thickness;
    public string Rock => _interval.Rock;
    public string Porosity => _interval.Porosity.ToString("F4");

    public IntervalRowViewModel(Interval interval) => _interval = interval;
}
