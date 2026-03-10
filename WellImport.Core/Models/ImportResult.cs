namespace WellImport.Core.Models;

/// <summary>
/// Результат операции импорта CSV: валидные скважины и все найденные ошибки
/// </summary>
public sealed class ImportResult
{
    public IReadOnlyList<Well> Wells { get; init; } = [];
    public IReadOnlyList<ValidationError> Errors { get; init; } = [];
}
