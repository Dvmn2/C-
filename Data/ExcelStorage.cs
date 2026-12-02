using System.Globalization;
using Lab5.Models;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace Lab5.Data;

/// <summary>
/// Чтение и запись базы данных в файл Excel (.xls).
/// </summary>
public static class ExcelStorage
{
    private const string MovementsSheet = "Движение товаров";
    private const string ProductsSheet = "Товар";
    private const string StoresSheet = "Магазин";

    private static readonly string[] MovementsHeaders =
    {
        "ID операции", "Дата", "ID магазина", "Артикул", "Количество упаковок, шт", "Тип операции",
    };

    private static readonly string[] ProductsHeaders =
    {
        "Артикул", "Отдел", "Наименование товара", "Ед_изм", "Количество в упаковке", "Цена за упаковку",
    };

    private static readonly string[] StoresHeaders = { "ID магазина", "Район", "Адрес" };

    private static readonly string[] DateFormats = { "dd.MM.yyyy", "d.M.yyyy", "M/d/yyyy", "yyyy-MM-dd" };

    /// <summary>
    /// Загружает базу данных из файла .xls.
    /// </summary>
    /// <param name="path">Путь к файлу.</param>
    /// <returns>Заполненная база данных.</returns>
    public static Database Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к файлу не задан.", nameof(path));
        }

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Файл \"{path}\" не найден.", path);
        }

        if (!string.Equals(Path.GetExtension(path), ".xls", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Поддерживаются только файлы формата .xls.");
        }

        IWorkbook workbook;
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            try
            {
                workbook = new HSSFWorkbook(stream);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Файл повреждён или не является книгой Excel (.xls).", ex);
            }
        }

        var database = new Database();

        database.Stores.AddRange(ReadRows(workbook, StoresSheet, ParseStore));
        database.Products.AddRange(ReadRows(workbook, ProductsSheet, ParseProduct));
        database.Movements.AddRange(ReadRows(workbook, MovementsSheet, ParseMovement));

        ValidateIntegrity(database);

        return database;
    }

    /// <summary>
    /// Сохраняет базу данных в файл .xls (через временный файл).
    /// </summary>
    /// <param name="database">База данных.</param>
    /// <param name="path">Путь к файлу.</param>
    public static void Save(Database database, string path)
    {
        ArgumentNullException.ThrowIfNull(database);

        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к файлу не задан.", nameof(path));
        }

        if (!string.Equals(Path.GetExtension(path), ".xls", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("Файл для сохранения должен иметь расширение .xls.");
        }

        IWorkbook workbook = new HSSFWorkbook();

        ICellStyle dateStyle = workbook.CreateCellStyle();
        dateStyle.DataFormat = workbook.CreateDataFormat().GetFormat("dd.mm.yyyy");

        WriteSheet(workbook, MovementsSheet, MovementsHeaders, database.Movements, (row, item) =>
        {
            row.CreateCell(0).SetCellValue(item.Id);

            ICell dateCell = row.CreateCell(1);
            dateCell.SetCellValue(item.Date);
            dateCell.CellStyle = dateStyle;

            row.CreateCell(2).SetCellValue(item.StoreId);
            row.CreateCell(3).SetCellValue(item.Article);
            row.CreateCell(4).SetCellValue(item.PacksCount);
            row.CreateCell(5).SetCellValue(item.OperationType.ToDisplayString());
        });

        WriteSheet(workbook, ProductsSheet, ProductsHeaders, database.Products, (row, item) =>
        {
            row.CreateCell(0).SetCellValue(item.Article);
            row.CreateCell(1).SetCellValue(item.Department);
            row.CreateCell(2).SetCellValue(item.Name);
            row.CreateCell(3).SetCellValue(item.Unit);
            row.CreateCell(4).SetCellValue(item.QuantityInPack);
            row.CreateCell(5).SetCellValue((double)item.PricePerPack);
        });

        WriteSheet(workbook, StoresSheet, StoresHeaders, database.Stores, (row, item) =>
        {
            row.CreateCell(0).SetCellValue(item.Id);
            row.CreateCell(1).SetCellValue(item.District);
            row.CreateCell(2).SetCellValue(item.Address);
        });

        string tempPath = path + ".tmp";

        try
        {
            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(stream);
            }

            File.Move(tempPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    private static List<T> ReadRows<T>(IWorkbook workbook, string sheetName, Func<IRow, T> parse)
    {
        ISheet? sheet = workbook.GetSheet(sheetName);

        if (sheet is null)
        {
            throw new InvalidDataException($"В файле отсутствует лист \"{sheetName}\".");
        }

        return Enumerable.Range(1, sheet.LastRowNum)
            .Select(index => (Index: index, Row: sheet.GetRow(index)))
            .Where(item => item.Row is not null && !IsEmptyRow(item.Row))
            .Select(item => ParseRow(sheetName, item.Index + 1, item.Row, parse))
            .ToList();
    }

    private static T ParseRow<T>(string sheetName, int rowNumber, IRow row, Func<IRow, T> parse)
    {
        try
        {
            return parse(row);
        }
        catch (Exception ex) when (ex is FormatException or InvalidDataException or ArgumentException)
        {
            throw new InvalidDataException($"Лист \"{sheetName}\", строка {rowNumber}: {ex.Message}", ex);
        }
    }

    private static bool IsEmptyRow(IRow row)
    {
        return row.Cells.All(cell => cell.CellType == CellType.Blank || string.IsNullOrWhiteSpace(cell.ToString()));
    }

    private static Movement ParseMovement(IRow row)
    {
        string typeText = GetString(row, 5);

        if (!OperationTypeExtensions.TryParse(typeText, out OperationType type))
        {
            throw new FormatException($"неизвестный тип операции \"{typeText}\".");
        }

        return new Movement(
            GetInt(row, 0),
            GetDate(row, 1),
            GetString(row, 2),
            GetInt(row, 3),
            GetInt(row, 4),
            type);
    }

    private static Product ParseProduct(IRow row)
    {
        return new Product(
            GetInt(row, 0),
            GetString(row, 1),
            GetString(row, 2),
            GetString(row, 3),
            GetInt(row, 4),
            GetDecimal(row, 5));
    }

    private static Store ParseStore(IRow row)
    {
        return new Store(GetString(row, 0), GetString(row, 1), GetString(row, 2));
    }

    private static void ValidateIntegrity(Database database)
    {
        var duplicateMovement = database.Movements.GroupBy(m => m.Id).FirstOrDefault(g => g.Count() > 1);

        if (duplicateMovement is not null)
        {
            throw new InvalidDataException($"Повторяется ID операции {duplicateMovement.Key}.");
        }

        var duplicateProduct = database.Products.GroupBy(p => p.Article).FirstOrDefault(g => g.Count() > 1);

        if (duplicateProduct is not null)
        {
            throw new InvalidDataException($"Повторяется артикул {duplicateProduct.Key}.");
        }

        var duplicateStore = database.Stores.GroupBy(s => s.Id).FirstOrDefault(g => g.Count() > 1);

        if (duplicateStore is not null)
        {
            throw new InvalidDataException($"Повторяется ID магазина {duplicateStore.Key}.");
        }

        var storeIds = database.Stores.Select(s => s.Id).ToHashSet();
        var articles = database.Products.Select(p => p.Article).ToHashSet();

        Movement? broken = database.Movements.FirstOrDefault(
            m => !storeIds.Contains(m.StoreId) || !articles.Contains(m.Article));

        if (broken is not null)
        {
            throw new InvalidDataException(
                $"Операция {broken.Id} ссылается на несуществующий магазин или артикул.");
        }
    }

    private static string GetString(IRow row, int column)
    {
        ICell? cell = row.GetCell(column);

        if (cell is null)
        {
            return string.Empty;
        }

        return cell.CellType switch
        {
            CellType.String => cell.StringCellValue.Trim(),
            CellType.Numeric => cell.NumericCellValue.ToString(CultureInfo.InvariantCulture),
            _ => cell.ToString()?.Trim() ?? string.Empty,
        };
    }

    private static int GetInt(IRow row, int column)
    {
        ICell? cell = row.GetCell(column);

        if (cell is not null && cell.CellType == CellType.Numeric)
        {
            double value = cell.NumericCellValue;

            if (value % 1 != 0 || value > int.MaxValue || value < int.MinValue)
            {
                throw new FormatException($"в столбце {column + 1} ожидается целое число, найдено {value}.");
            }

            return (int)value;
        }

        string text = GetString(row, column);

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
        {
            throw new FormatException($"в столбце {column + 1} ожидается целое число, найдено \"{text}\".");
        }

        return result;
    }

    private static decimal GetDecimal(IRow row, int column)
    {
        ICell? cell = row.GetCell(column);

        if (cell is not null && cell.CellType == CellType.Numeric)
        {
            return (decimal)cell.NumericCellValue;
        }

        string text = GetString(row, column).Replace(',', '.');

        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
        {
            throw new FormatException($"в столбце {column + 1} ожидается число, найдено \"{text}\".");
        }

        return result;
    }

    private static DateTime GetDate(IRow row, int column)
    {
        ICell? cell = row.GetCell(column);

        if (cell is not null && cell.CellType == CellType.Numeric)
        {
            return DateTime.FromOADate(cell.NumericCellValue).Date;
        }

        string text = GetString(row, column);

        if (!DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
        {
            throw new FormatException($"в столбце {column + 1} ожидается дата, найдено \"{text}\".");
        }

        return result.Date;
    }

    private static void WriteSheet<T>(
        IWorkbook workbook,
        string sheetName,
        string[] headers,
        IEnumerable<T> items,
        Action<IRow, T> fillRow)
    {
        ISheet sheet = workbook.CreateSheet(sheetName);
        IRow headerRow = sheet.CreateRow(0);

        for (int i = 0; i < headers.Length; i++)
        {
            headerRow.CreateCell(i).SetCellValue(headers[i]);
            sheet.SetColumnWidth(i, 24 * 256);
        }

        int rowIndex = 1;

        foreach (T item in items)
        {
            fillRow(sheet.CreateRow(rowIndex), item);
            rowIndex++;
        }
    }
}
