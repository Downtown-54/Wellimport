using WellImport.Core.Models;
using WellImport.Core.Services;

await RunAsync(args);

static async Task RunAsync(string[] args)
{
    var filePath = ResolveFilePath(args);
    if (filePath is null) return;

    Console.WriteLine($"\nЗагрузка файла: {filePath}\n");

    ImportResult result;
    try
    {
        result = await CsvImporter.ImportAsync(filePath);
    }
    catch (Exception ex)
    {
        WriteError($"Не удалось прочитать файл: {ex.Message}");
        return;
    }

    var summaries = WellAnalyzer.Summarize(result.Wells);

    PrintSummaryTable(summaries);
    PrintErrors(result.Errors);

    // Экспорт в JSON
    var exportPath = Path.ChangeExtension(filePath, ".summary.json");
    try
    {
        await JsonExporter.ExportAsync(summaries, exportPath);
        Console.WriteLine($"\nСводка экспортирована в: {exportPath}");
    }
    catch (Exception ex)
    {
        WriteError($"Ошибка экспорта в JSON: {ex.Message}");
    }
}

static string? ResolveFilePath(string[] args)
{
    string? path;

    if (args.Length > 0)
    {
        path = args[0];
    }
    else
    {
        Console.Write("Укажите путь к CSV-файлу: ");
        path = Console.ReadLine()?.Trim().Trim('"');
    }

    if (string.IsNullOrWhiteSpace(path))
    {
        WriteError("Путь к файлу не указан.");
        return null;
    }

    if (!File.Exists(path))
    {
        WriteError($"Файл не найден: {path}");
        return null;
    }

    return path;
}

static void PrintSummaryTable(IReadOnlyList<WellSummary> summaries)
{
    if (summaries.Count == 0)
    {
        Console.WriteLine("Валидных скважин не найдено.\n");
        return;
    }

    const string sep = "─";
    var header  = $"{"Скважина",-10} {"X",8} {"Y",8} {"Глубина",10} {"Интервалы",10} {"Ср. пористость",16} {"Осн. порода",-15}";
    var divider = string.Concat(Enumerable.Repeat(sep, header.Length));

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Сводка по скважинам " + new string('═', header.Length - 22));
    Console.ResetColor();

    Console.WriteLine(header);
    Console.WriteLine(divider);

    foreach (var s in summaries)
    {
        Console.WriteLine(
            $"{s.WellId,-10} " +
            $"{s.X,8:F2} " +
            $"{s.Y,8:F2} " +
            $"{s.TotalDepth,10:F2} " +
            $"{s.IntervalCount,10} " +
            $"{s.WeightedAvgPorosity,16:F4} " +
            $"{s.DominantRock,-15}");
    }

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(new string('─', header.Length));
    Console.ResetColor();
    Console.WriteLine($"Итого скважин: {summaries.Count}\n");
}

static void PrintErrors(IReadOnlyList<ValidationError> errors)
{
    if (errors.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Ошибок валидации не найдено.");
        Console.ResetColor();
        return;
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"Ошибки валидации ({errors.Count})");
    Console.WriteLine(new string('─', 70));
    Console.ResetColor();

    foreach (var e in errors)
        Console.WriteLine(e);

    Console.WriteLine();
}

static void WriteError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"{message}");
    Console.ResetColor();
}
