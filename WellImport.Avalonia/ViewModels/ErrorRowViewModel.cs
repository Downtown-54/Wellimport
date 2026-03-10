using WellImport.Core.Models;

namespace WellImport.Avalonia.ViewModels;

/// <summary>
/// Строка в списке ошибок валидации
/// </summary>
public sealed class ErrorRowViewModel
{
    public int LineNumber { get; }
    public string WellId { get; }
    public string Description { get; }

    public ErrorRowViewModel(ValidationError error)
    {
        LineNumber = error.LineNumber;
        WellId = error.WellId;
        Description = error.Description;
    }
}
