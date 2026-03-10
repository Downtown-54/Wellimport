using WellImport.Core.Services;
using Xunit;

namespace WellImport.Tests;

public sealed class CsvImporterTests : IDisposable
{
    private readonly string _tempFile = Path.GetTempFileName();

    private void WriteCsv(params string[] dataLines)
    {
        var lines = new[] { "WellId;X;Y;DepthFrom;DepthTo;Rock;Porosity" }
            .Concat(dataLines);
        File.WriteAllLines(_tempFile, lines);
    }

    [Fact]
    public void ValidFile_CorrectWellCount()
    {
        WriteCsv(
            "A-001;82.10;55.20;0;10;Sandstone;0.18",
            "A-001;82.10;55.20;10;25;Limestone;0.07",
            "A-002;90.00;60.00;0;15;Shale;0.04");

        var result = CsvImporter.Import(_tempFile);

        Assert.Equal(2, result.Wells.Count);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ValidFile_CorrectIntervalCountPerWell()
    {
        WriteCsv(
            "A-001;82.10;55.20;0;10;Sandstone;0.18",
            "A-001;82.10;55.20;10;25;Limestone;0.07",
            "A-002;90.00;60.00;0;15;Shale;0.04");

        var result = CsvImporter.Import(_tempFile);

        var a001 = result.Wells.Single(w => w.WellId == "A-001");
        Assert.Equal(2, a001.Intervals.Count);
    }

    [Fact]
    public void DepthFromGreaterThanDepthTo_ReturnsError()
    {
        WriteCsv("A-001;82.10;55.20;25;10;Sandstone;0.18");

        var result = CsvImporter.Import(_tempFile);

        Assert.Single(result.Errors);
        Assert.Contains("DepthFrom", result.Errors[0].Description);
    }

    [Fact]
    public void NegativeDepthFrom_ReturnsError()
    {
        WriteCsv("A-001;82.10;55.20;-5;10;Sandstone;0.18");

        var result = CsvImporter.Import(_tempFile);

        Assert.Contains(result.Errors, e => e.Description.Contains("DepthFrom"));
    }

    [Fact]
    public void PorosityAboveOne_ReturnsError()
    {
        WriteCsv("A-001;82.10;55.20;0;10;Sandstone;1.50");

        var result = CsvImporter.Import(_tempFile);

        Assert.Single(result.Errors);
        Assert.Contains("Пористость", result.Errors[0].Description);
    }

    [Fact]
    public void EmptyRock_ReturnsError()
    {
        WriteCsv("A-001;82.10;55.20;0;10;;0.18");

        var result = CsvImporter.Import(_tempFile);

        Assert.Single(result.Errors);
        Assert.Contains("породы", result.Errors[0].Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OverlappingIntervals_ReturnsTwoErrors()
    {
        WriteCsv(
            "A-001;82.10;55.20;0;15;Sandstone;0.18",
            "A-001;82.10;55.20;10;25;Limestone;0.07");

        var result = CsvImporter.Import(_tempFile);

        Assert.Equal(2, result.Errors.Count);
        Assert.All(result.Errors, e => Assert.Contains("пересекается", e.Description, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void WrongColumnCount_ReturnsError()
    {
        WriteCsv("A-001;82.10;55.20;0;10;Sandstone");

        var result = CsvImporter.Import(_tempFile);

        Assert.Single(result.Errors);
    }

    [Fact]
    public void ErrorLineNumber_IsCorrect()
    {
        WriteCsv(
            "A-001;82.10;55.20;0;10;Sandstone;0.18",  // строка 2 — валидная
            "A-001;82.10;55.20;5;10;Limestone;1.99"); // строка 3 — ошибка пористости

        var result = CsvImporter.Import(_tempFile);

        Assert.Single(result.Errors);
        Assert.Equal(3, result.Errors[0].LineNumber);
    }

    [Fact]
    public async Task ImportAsync_ReturnsSameResultAsSync()
    {
        WriteCsv(
            "A-001;82.10;55.20;0;10;Sandstone;0.18",
            "A-002;90.00;60.00;0;15;Shale;0.04");

        var sync = CsvImporter.Import(_tempFile);
        var async_ = await CsvImporter.ImportAsync(_tempFile);

        Assert.Equal(sync.Wells.Count, async_.Wells.Count);
        Assert.Equal(sync.Errors.Count, async_.Errors.Count);
    }

    public void Dispose() => File.Delete(_tempFile);
}
