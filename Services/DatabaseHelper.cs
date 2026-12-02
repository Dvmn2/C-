using Lab5.Data;
using Lab5.Models;

namespace Lab5.Services;

/// <summary>
/// Таблицы базы данных.
/// </summary>
public enum TableKind
{
    Movements,
    Products,
    Stores,
}

/// <summary>
/// Вспомогательный класс: весь функционал приложения реализован LINQ-запросами.
/// </summary>
public class DatabaseHelper
{
    private const string LiquidUnit = "мл";

    private readonly Database _database;

    public DatabaseHelper(Database database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
    }

    /// <summary>Загружает базу данных из Excel-файла.</summary>
    public static DatabaseHelper LoadFromExcel(string path)
    {
        return new DatabaseHelper(ExcelStorage.Load(path));
    }

    /// <summary>Сохраняет базу данных в Excel-файл.</summary>
    public void SaveToExcel(string path)
    {
        ExcelStorage.Save(_database, path);
    }

    // ---------- Просмотр ----------

    public int Count(TableKind table)
    {
        return table switch
        {
            TableKind.Movements => _database.Movements.Count(),
            TableKind.Products => _database.Products.Count(),
            TableKind.Stores => _database.Stores.Count(),
            _ => throw new ArgumentOutOfRangeException(nameof(table)),
        };
    }

    public string GetHeader(TableKind table)
    {
        return table switch
        {
            TableKind.Movements => Movement.Header,
            TableKind.Products => Product.Header,
            TableKind.Stores => Store.Header,
            _ => throw new ArgumentOutOfRangeException(nameof(table)),
        };
    }

    public IEnumerable<string> GetLines(TableKind table)
    {
        return table switch
        {
            TableKind.Movements => _database.Movements.OrderBy(m => m.Id).Select(m => m.ToString()),
            TableKind.Products => _database.Products.OrderBy(p => p.Article).Select(p => p.ToString()),
            TableKind.Stores => _database.Stores.OrderBy(s => s.Id.Length).ThenBy(s => s.Id).Select(s => s.ToString()),
            _ => throw new ArgumentOutOfRangeException(nameof(table)),
        };
    }

    // ---------- Справочные выборки (для подсказок и проверки ввода) ----------

    public bool StoreExists(string id)
    {
        return _database.Stores.Any(s => s.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public bool ProductExists(int article)
    {
        return _database.Products.Any(p => p.Article == article);
    }

    public bool MovementExists(int id)
    {
        return _database.Movements.Any(m => m.Id == id);
    }

    public int NextMovementId()
    {
        return _database.Movements.Select(m => m.Id).DefaultIfEmpty(0).Max() + 1;
    }

    public int NextArticle()
    {
        return _database.Products.Select(p => p.Article).DefaultIfEmpty(0).Max() + 1;
    }

    public IReadOnlyList<string> GetDepartments()
    {
        return _database.Products.Select(p => p.Department).Distinct().OrderBy(d => d).ToList();
    }

    public IReadOnlyList<string> GetUnits()
    {
        return _database.Products.Select(p => p.Unit).Distinct().OrderBy(u => u).ToList();
    }

    public IReadOnlyList<string> GetDistricts()
    {
        return _database.Stores.Select(s => s.District).Distinct().OrderBy(d => d).ToList();
    }

    // ---------- Удаление по ключу ----------

    public OperationResult DeleteMovement(int id)
    {
        int removed = _database.Movements.RemoveAll(m => m.Id == id);

        return removed > 0
            ? OperationResult.Ok($"Операция {id} удалена.")
            : OperationResult.Fail($"Операция с ID {id} не найдена.");
    }

    public OperationResult DeleteProduct(int article)
    {
        if (!ProductExists(article))
        {
            return OperationResult.Fail($"Товар с артикулом {article} не найден.");
        }

        int usages = _database.Movements.Count(m => m.Article == article);

        if (usages > 0)
        {
            return OperationResult.Fail(
                $"Нельзя удалить товар {article}: на него ссылаются операции ({usages} шт.). Сначала удалите их.");
        }

        _database.Products.RemoveAll(p => p.Article == article);

        return OperationResult.Ok($"Товар {article} удалён.");
    }

    public OperationResult DeleteStore(string id)
    {
        if (!StoreExists(id))
        {
            return OperationResult.Fail($"Магазин с ID {id} не найден.");
        }

        int usages = _database.Movements.Count(m => m.StoreId.Equals(id, StringComparison.OrdinalIgnoreCase));

        if (usages > 0)
        {
            return OperationResult.Fail(
                $"Нельзя удалить магазин {id}: на него ссылаются операции ({usages} шт.). Сначала удалите их.");
        }

        _database.Stores.RemoveAll(s => s.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

        return OperationResult.Ok($"Магазин {id} удалён.");
    }

    // ---------- Добавление ----------

    public OperationResult AddMovement(Movement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);

        if (MovementExists(movement.Id))
        {
            return OperationResult.Fail($"Операция с ID {movement.Id} уже существует.");
        }

        if (!StoreExists(movement.StoreId))
        {
            return OperationResult.Fail($"Магазин {movement.StoreId} не найден.");
        }

        if (!ProductExists(movement.Article))
        {
            return OperationResult.Fail($"Товар с артикулом {movement.Article} не найден.");
        }

        _database.Movements.Add(movement);

        return OperationResult.Ok($"Операция {movement.Id} добавлена.");
    }

    public OperationResult AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (ProductExists(product.Article))
        {
            return OperationResult.Fail($"Товар с артикулом {product.Article} уже существует.");
        }

        _database.Products.Add(product);

        return OperationResult.Ok($"Товар {product.Article} добавлен.");
    }

    public OperationResult AddStore(Store store)
    {
        ArgumentNullException.ThrowIfNull(store);

        if (StoreExists(store.Id))
        {
            return OperationResult.Fail($"Магазин с ID {store.Id} уже существует.");
        }

        _database.Stores.Add(store);

        return OperationResult.Ok($"Магазин {store.Id} добавлен.");
    }

    // ---------- Запросы ----------

    /// <summary>
    /// Запрос 1 (одна таблица, перечень): товары отдела с ценой за упаковку не ниже заданной,
    /// по убыванию цены.
    /// </summary>
    public IReadOnlyList<Product> GetProductsByDepartment(string department, decimal minPrice)
    {
        return _database.Products
            .Where(p => p.Department.Equals(department, StringComparison.OrdinalIgnoreCase)
                && p.PricePerPack >= minPrice)
            .OrderByDescending(p => p.PricePerPack)
            .ThenBy(p => p.Article)
            .ToList();
    }

    /// <summary>
    /// Запрос 2 (две таблицы, одно значение): количество упаковок, проданных магазинами района за период.
    /// </summary>
    public long CountSoldPacksByDistrict(string district, DateTime startDate, DateTime endDate)
    {
        return (from movement in _database.Movements
                join store in _database.Stores on movement.StoreId equals store.Id
                where movement.OperationType == OperationType.Sale
                    && store.District.Equals(district, StringComparison.OrdinalIgnoreCase)
                    && movement.Date >= startDate.Date
                    && movement.Date <= endDate.Date
                select (long)movement.PacksCount).Sum();
    }

    /// <summary>
    /// Запрос 3 (три таблицы, перечень): выручка магазинов от продаж товаров отдела за период,
    /// по убыванию выручки.
    /// </summary>
    public IReadOnlyList<StoreRevenue> GetRevenueByStore(string department, DateTime startDate, DateTime endDate)
    {
        var query = from movement in _database.Movements
                    join product in _database.Products on movement.Article equals product.Article
                    join store in _database.Stores on movement.StoreId equals store.Id
                    where movement.OperationType == OperationType.Sale
                        && product.Department.Equals(department, StringComparison.OrdinalIgnoreCase)
                        && movement.Date >= startDate.Date
                        && movement.Date <= endDate.Date
                    group movement.PacksCount * product.PricePerPack by store into storeGroup
                    select new StoreRevenue(storeGroup.Key.Id, storeGroup.Key.Address, storeGroup.Sum());

        return query
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => r.StoreId, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// Запрос 4 (три таблицы, одно значение): общий объём (л) проданных жидких товаров (в мл),
    /// в названии которых есть заданный текст, магазинами на заданной улице за период.
    /// </summary>
    public decimal GetSoldVolumeInLiters(string nameFragment, string street, DateTime startDate, DateTime endDate)
    {
        return (from movement in _database.Movements
                join product in _database.Products on movement.Article equals product.Article
                join store in _database.Stores on movement.StoreId equals store.Id
                where movement.OperationType == OperationType.Sale
                    && product.Unit.Equals(LiquidUnit, StringComparison.OrdinalIgnoreCase)
                    && product.Name.Contains(nameFragment, StringComparison.OrdinalIgnoreCase)
                    && store.Address.Contains(street, StringComparison.OrdinalIgnoreCase)
                    && movement.Date >= startDate.Date
                    && movement.Date <= endDate.Date
                select (decimal)movement.PacksCount * product.QuantityInPack / 1000m).Sum();
    }
}
