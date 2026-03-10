using System.Collections.ObjectModel;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WellImport.Core.Services;

namespace WellImport.Avalonia.ViewModels;

/// <summary>
/// Главный ViewModel: управляет загрузкой файла, состоянием таблиц и статусной строкой
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    public ObservableCollection<WellRowViewModel> Wells { get; } = [];
    public ObservableCollection<ErrorRowViewModel> Errors { get; } = [];
    public ObservableCollection<IntervalRowViewModel> SelectedIntervals { get; } = [];

    [ObservableProperty]
    private string _statusText = "Откройте CSV-файл для начала работы";

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _selectedWellId = string.Empty;

    [ObservableProperty]
    private bool _hasErrors;

    [ObservableProperty]
    private bool _hasWells;

    public IStorageProvider? StorageProvider { get; set; }

    private WellRowViewModel? _selectedWell;
    public WellRowViewModel? SelectedWell
    {
        get => _selectedWell;
        set
        {
            if (SetProperty(ref _selectedWell, value) && value is not null)
            {
                SelectedWellId = $"Интервалы скважины: {value.WellId}";
                SelectedIntervals.Clear();
                foreach (var row in value.Intervals)
                    SelectedIntervals.Add(row);
            }
        }
    }

    [RelayCommand]
    private async Task OpenFileAsync()
    {
        if (StorageProvider is null) return;

        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите CSV-файл",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("CSV файлы") { Patterns = ["*.csv"] },
                new FilePickerFileType("Все файлы") { Patterns = ["*.*"] }
            ]
        });

        if (files.Count == 0) return;

        var path = files[0].TryGetLocalPath();
        if (path is null) return;

        await LoadFileAsync(path);
    }

    [RelayCommand]
    private async Task ExportJsonAsync()
    {
        if (StorageProvider is null || Wells.Count == 0) return;

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить сводку как JSON",
            DefaultExtension = "json",
            SuggestedFileName = "wells_summary",
            FileTypeChoices =
            [
                new FilePickerFileType("JSON файлы") { Patterns = ["*.json"] }
            ]
        });

        if (file is null) return;

        var path = file.TryGetLocalPath();
        if (path is null) return;

        try
        {
            var summaries = Wells.Select(w => w.Summary);
            await JsonExporter.ExportAsync(summaries, path);
            StatusText = $"Экспорт завершён: {path}";
        }
        catch (Exception ex)
        {
            StatusText = $"Ошибка экспорта: {ex.Message}";
        }
    }

    private async Task LoadFileAsync(string path)
    {
        IsLoading = true;
        StatusText = "Загрузка…";
        FilePath = path;

        Wells.Clear();
        Errors.Clear();
        SelectedIntervals.Clear();
        SelectedWellId = string.Empty;

        try
        {
            var result = await CsvImporter.ImportAsync(path);
            var summaries = WellAnalyzer.Summarize(result.Wells)
                                         .ToDictionary(s => s.WellId);

            foreach (var well in result.Wells)
            {
                if (summaries.TryGetValue(well.WellId, out var summary))
                    Wells.Add(new WellRowViewModel(well, summary));
            }

            foreach (var err in result.Errors)
                Errors.Add(new ErrorRowViewModel(err));

            HasWells = Wells.Count > 0;
            HasErrors = Errors.Count > 0;

            StatusText = $"Загружено скважин: {Wells.Count}" +
                         (Errors.Count > 0 ? $" | Ошибок: {Errors.Count}" : " | Ошибок нет");
        }
        catch (Exception ex)
        {
            StatusText = $"Не удалось загрузить файл: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}