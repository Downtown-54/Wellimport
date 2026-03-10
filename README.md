WellImport — C# / .NET 8

Модуль импорта данных по скважинам из CSV-файла с валидацией, сводным анализом и графическим интерфейсом.

Структура проекта
```
WellImport/
├── WellImport.sln
├── sample_wells.csv                      ← пример входного файла
│
├── WellImport.Core/                      ← библиотека бизнес-логики
│   ├── Models/
│   │   ├── Interval.cs
│   │   ├── Well.cs
│   │   ├── ValidationError.cs
│   │   ├── WellSummary.cs
│   │   └── ImportResult.cs
│   └── Services/
│       ├── CsvImporter.cs                ← async CSV-парсинг + валидация
│       ├── WellAnalyzer.cs               ← расчёт сводной информации
│       └── JsonExporter.cs               ← экспорт в JSON
│
├── WellImport.Avalonia/                  ← десктопный GUI (Avalonia UI 11)
│   ├── ViewModels/
│   │   ├── MainViewModel.cs
│   │   ├── WellRowViewModel.cs
│   │   ├── IntervalRowViewModel.cs
│   │   └── ErrorRowViewModel.cs
│   └── Views/
│       ├── MainWindow.axaml              ← разметка главного окна
│       └── MainWindow.axaml.cs
│
├── WellImport.Console/                   ← консольный вариант
│   └── Program.cs
│
└── WellImport.Tests/                     ← unit-тесты (xUnit)
    ├── CsvImporterTests.cs
    └── WellAnalyzerTests.cs
```
Запуск

```bash
# Сборка всего решения
dotnet build WellImport.sln

# ── GUI (Avalonia) ─────────────────────────────────────────────────────────
dotnet run --project WellImport.Avalonia

# ── Консоль ────────────────────────────────────────────────────────────────
dotnet run --project WellImport.Console -- sample_wells.csv

# ── Тесты ──────────────────────────────────────────────────────────────────
dotnet test WellImport.Tests

Реализованные функции
Обязательные
| Импорт CSV (разделитель `;`) | ✅ |
| Модели `Well`, `Interval` | ✅ |
| Валидация: DepthFrom < DepthTo | ✅ |
| Валидация: DepthFrom >= 0 | ✅ |
| Валидация: пористость в [0..1] | ✅ |
| Валидация: тип породы не пустой | ✅ |
| Валидация: нет пересечений интервалов | ✅ |
| Ошибки с номером строки, WellId, описанием | ✅ |
| Общая глубина (макс. DepthTo) | ✅ |
| Количество интервалов | ✅ |
| Взвешенная средняя пористость | ✅ |
| Преобладающая порода по мощности | ✅ |

Дополнительные
| GUI — Avalonia UI 11 с тремя таблицами | ✅ |
| Async загрузка (`async/await`) | ✅ |
| Экспорт в JSON через диалог сохранения | ✅ |
| Unit-тесты xUnit (14 тест-кейсов) | ✅ |
