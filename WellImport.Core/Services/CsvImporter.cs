using System.Globalization;
using WellImport.Core.Models;

namespace WellImport.Core.Services;

/// <summary>
/// Разбирает CSV-файл с разделителем «точка с запятой» и формирует скважины с интервалами.
/// Некорректные строки собираются как <see cref="ValidationError"/>,
/// чтобы остальной файл мог быть обработан в штатном режиме
/// </summary>
public static class CsvImporter
{
    private const char Separator = ';';
    private const int  ExpectedColumnCount = 7;

    public static Task<ImportResult> ImportAsync(string filePath, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        return Task.Run(() => Import(filePath), ct);
    }

    public static ImportResult Import(string filePath)
    {
        var rawRows = ReadRawRows(filePath, out var parseErrors);
        var (wells, validationErrors) = GroupAndValidate(rawRows);

        var allErrors = parseErrors
            .Concat(validationErrors)
            .OrderBy(e => e.LineNumber)
            .ToList();

        return new ImportResult
        {
            Wells = wells,
            Errors = allErrors
        };
    }

    private static List<RawRow> ReadRawRows(string filePath, out List<ValidationError> parseErrors)
    {
        parseErrors = [];
        var rows = new List<RawRow>();

        using var reader = new StreamReader(filePath);

        reader.ReadLine();

        int lineNumber = 1;
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(Separator);
            if (parts.Length != ExpectedColumnCount)
            {
                parseErrors.Add(new ValidationError
                {
                    LineNumber = lineNumber,
                    WellId = parts.Length > 0 ? parts[0].Trim() : "?",
                    Description = $"Ожидалось {ExpectedColumnCount} столбцов, найдено {parts.Length}."
                });
                continue;
            }

            var wellId = parts[0].Trim();

            if (!TryParseDouble(parts[1], out var x) ||
                !TryParseDouble(parts[2], out var y) ||
                !TryParseDouble(parts[3], out var depthFrom)||
                !TryParseDouble(parts[4], out var depthTo) ||
                !TryParseDouble(parts[6], out var porosity))
            {
                parseErrors.Add(new ValidationError
                {
                    LineNumber = lineNumber,
                    WellId = wellId,
                    Description = "Одно или несколько числовых полей не удалось разобрать."
                });
                continue;
            }

            rows.Add(new RawRow(lineNumber, wellId, x, y,
                                depthFrom, depthTo,
                                parts[5].Trim(), porosity));
        }

        return rows;
    }

    private static (List<Well> Wells, List<ValidationError> Errors)
        GroupAndValidate(List<RawRow> rawRows)
    {
        var errors = new List<ValidationError>();

        // Группируем строки по WellId, сохраняя порядок их появления
        var groups = rawRows
            .GroupBy(r => r.WellId, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var wells = new List<Well>(groups.Count);

        foreach (var group in groups)
        {
            // Координаты берём из первой строки группы.
            // Несоответствие координат между строками одной скважины
            // в данной версии не валидируется (при необходимости легко добавить).
            var firstRow = group.First();
            var well = new Well
            {
                WellId = firstRow.WellId,
                X      = firstRow.X,
                Y      = firstRow.Y
            };

            // Построчная валидация
            var validRows = new List<RawRow>();
            foreach (var row in group)
            {
                var rowErrors = ValidateRow(row);
                if (rowErrors.Count > 0)
                    errors.AddRange(rowErrors);
                else
                    validRows.Add(row);
            }

            // Межстрочная проверка: пересечение интервалов
            // (только среди строк, прошедших построчную валидацию)
            var overlapErrors = CheckOverlaps(validRows);
            errors.AddRange(overlapErrors);

            // Добавляем только интервалы, прошедшие все проверки
            var overlapping = overlapErrors.Select(e => e.LineNumber).ToHashSet();
            foreach (var row in validRows)
            {
                if (overlapping.Contains(row.LineNumber)) continue;

                well.AddInterval(new Interval
                {
                    DepthFrom = row.DepthFrom,
                    DepthTo   = row.DepthTo,
                    Rock      = row.Rock,
                    Porosity  = row.Porosity
                });
            }

            wells.Add(well);
        }

        return (wells, errors);
    }

    private static List<ValidationError> ValidateRow(RawRow row)
    {
        var errors = new List<ValidationError>();

        if (row.DepthFrom < 0)
            errors.Add(Error(row, $"DepthFrom ({row.DepthFrom}) должен быть >= 0."));

        if (row.DepthFrom >= row.DepthTo)
            errors.Add(Error(row, $"DepthFrom ({row.DepthFrom}) должен быть меньше DepthTo ({row.DepthTo})."));

        if (row.Porosity < 0 || row.Porosity > 1)
            errors.Add(Error(row, $"Пористость ({row.Porosity}) должна находиться в диапазоне [0..1]."));

        if (string.IsNullOrWhiteSpace(row.Rock))
            errors.Add(Error(row, "Тип породы не должен быть пустым."));

        return errors;
    }

    private static List<ValidationError> CheckOverlaps(List<RawRow> rows)
    {
        var errors  = new List<ValidationError>();
        var sorted  = rows.OrderBy(r => r.DepthFrom).ToList();
        var flagged = new HashSet<int>(); // номера строк, уже попавших в ошибку

        for (int i = 0; i < sorted.Count - 1; i++)
        {
            var current = sorted[i];
            var next    = sorted[i + 1];

            if (current.DepthTo > next.DepthFrom)
            {
                if (flagged.Add(current.LineNumber))
                    errors.Add(Error(current,
                        $"Интервал [{current.DepthFrom}–{current.DepthTo}] пересекается " +
                        $"с [{next.DepthFrom}–{next.DepthTo}] (строка {next.LineNumber})."));

                if (flagged.Add(next.LineNumber))
                    errors.Add(Error(next,
                        $"Интервал [{next.DepthFrom}–{next.DepthTo}] пересекается " +
                        $"с [{current.DepthFrom}–{current.DepthTo}] (строка {current.LineNumber})."));
            }
        }

        return errors;
    }

    private static ValidationError Error(RawRow row, string description) =>
        new() { LineNumber = row.LineNumber, WellId = row.WellId, Description = description };

    private static bool TryParseDouble(string s, out double value) =>
        double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private sealed record RawRow(
        int    LineNumber,
        string WellId,
        double X,
        double Y,
        double DepthFrom,
        double DepthTo,
        string Rock,
        double Porosity);
}
