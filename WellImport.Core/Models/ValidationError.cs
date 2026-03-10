namespace WellImport.Core.Models;

/// <summary>
/// Описывает одну ошибку валидации, привязанную к конкретной строке CSV
/// </summary>
public sealed class ValidationError
{
    public int LineNumber { get; init; }
    public string WellId { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;

    public override string ToString() =>
        $"Строка {LineNumber,4} | Скважина {WellId,-10} | {Description}";
}
