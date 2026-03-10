using CommunityToolkit.Mvvm.ComponentModel;
using WellImport.Core.Models;

namespace WellImport.Avalonia.ViewModels;

/// <summary>
/// Строка в таблице скважин. Хранит сводку и оригинальный объект Well
/// для отображения списка интервалов при выборе
/// </summary>
public sealed partial class WellRowViewModel : ObservableObject
{
    public Well Well { get; }
    public WellSummary Summary { get; }
    public string WellId => Summary.WellId;
    public double X => Summary.X;
    public double Y => Summary.Y;
    public double TotalDepth => Summary.TotalDepth;
    public int IntervalCount => Summary.IntervalCount;
    public string WeightedAvgPorosity => Summary.WeightedAvgPorosity.ToString("F4");
    public string DominantRock => Summary.DominantRock;
    public IReadOnlyList<IntervalRowViewModel> Intervals { get; }

    public WellRowViewModel(Well well, WellSummary summary)
    {
        Well = well;
        Summary = summary;
        Intervals = well.Intervals
            .Select(i => new IntervalRowViewModel(i))
            .ToList();
    }
}
