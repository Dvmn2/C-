using System.Globalization;
using System.Text;
using Lab5.Models;
using Lab5.Services;
using Lab5.UI;

namespace Lab5;

/// <summary>
/// Консольное приложение «Продукты»: LINQ-запросы к базе данных из Excel.
/// </summary>
internal static class Program
{
    private const string DefaultFileName = "LR5-var10.xls";
    private const int PageSize = 20;
    private const int MaxId = 1_000_000_000;

    private static DatabaseHelper? _helper;
    private static string? _filePath;
    private static bool _isModified;

    private static void Main()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

        try
        {
            RunMainMenu();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
            Console.WriteLine("Ввод завершён. Работа программы остановлена.");
        }
    }

    private static void RunMainMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== БАЗА ДАННЫХ «ПРОДУКТЫ» ===");
            Console.WriteLine("1. Загрузить базу данных из Excel-файла");
            Console.WriteLine("2. Просмотр базы данных");
            Console.WriteLine("3. Удалить элемент (по ключу)");
            Console.WriteLine("4. Добавить элемент");
            Console.WriteLine("5. Запросы");
            Console.WriteLine("6. Сохранить изменения в Excel-файл");
            Console.WriteLine("0. Выход");

            int choice = InputReader.ReadInt("Выберите пункт", 0, 6);

            if (choice == 0)
            {
                if (ConfirmDiscardChanges())
                {
                    return;
                }

                continue;
            }

            if (choice != 1 && _helper is null)
            {
                Console.WriteLine("Сначала загрузите базу данных (пункт 1).");
                continue;
            }

            ExecuteSafely(() =>
            {
                switch (choice)
                {
                    case 1:
                        LoadDatabase();
                        break;
                    case 2:
                        ViewDatabase();
                        break;
                    case 3:
                        DeleteItem();
                        break;
                    case 4:
                        AddItem();
                        break;
                    case 5:
                        RunQueriesMenu();
                        break;
                    case 6:
                        SaveDatabase();
                        break;
                }
            });
        }
    }

    private static void ExecuteSafely(Action action)
    {
        try
        {
            action();
        }
        catch (EndOfStreamException)
        {
            throw;
        }
        catch (FileNotFoundException ex)
        {
            InputReader.PrintError(ex.Message);
        }
        catch (InvalidDataException ex)
        {
            InputReader.PrintError($"некорректные данные. {ex.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            InputReader.PrintError("нет доступа к файлу. Проверьте права или закройте файл в Excel.");
        }
        catch (IOException ex)
        {
            InputReader.PrintError($"не удалось выполнить операцию с файлом: {ex.Message}");
        }
        catch (Exception ex)
        {
            InputReader.PrintError($"непредвиденная ошибка: {ex.Message}");
        }
    }

    private static bool ConfirmDiscardChanges()
    {
        return !_isModified
            || InputReader.ReadYesNo("Есть несохранённые изменения. Выйти без сохранения?");
    }

    private static DatabaseHelper Helper =>
        _helper ?? throw new InvalidOperationException("База данных не загружена.");

    // ---------- 1. Загрузка ----------

    private static void LoadDatabase()
    {
        if (_helper is not null && _isModified && !ConfirmDiscardChanges())
        {
            return;
        }

        string input = InputReader.ReadString(
            $"Путь к файлу .xls (Enter = {DefaultFileName})",
            allowEmpty: true,
            maxLength: 260).Trim('"');

        string path = ResolvePath(string.IsNullOrWhiteSpace(input) ? DefaultFileName : input);

        DatabaseHelper helper = DatabaseHelper.LoadFromExcel(path);

        _helper = helper;
        _filePath = path;
        _isModified = false;

        Console.WriteLine($"База данных загружена из «{path}».");
        Console.WriteLine(
            $"Операций: {helper.Count(TableKind.Movements)}, " +
            $"товаров: {helper.Count(TableKind.Products)}, " +
            $"магазинов: {helper.Count(TableKind.Stores)}.");
    }

    private static string ResolvePath(string path)
    {
        if (File.Exists(path))
        {
            return Path.GetFullPath(path);
        }

        string alternative = Path.Combine(AppContext.BaseDirectory, path);

        return File.Exists(alternative) ? alternative : path;
    }

    // ---------- 2. Просмотр ----------

    private static void ViewDatabase()
    {
        TableKind? table = ChooseTable("Какую таблицу показать?");

        if (table is null)
        {
            return;
        }

        int total = Helper.Count(table.Value);

        Console.WriteLine();
        Console.WriteLine(Helper.GetHeader(table.Value));
        Console.WriteLine(new string('-', 72));

        int shown = 0;

        foreach (string[] page in Helper.GetLines(table.Value).Chunk(PageSize))
        {
            foreach (string line in page)
            {
                Console.WriteLine(line);
            }

            shown += page.Length;

            if (shown >= total)
            {
                break;
            }

            Console.Write($"Показано {shown} из {total}. Enter — далее, q — завершить просмотр: ");

            if (InputReader.ReadLine().Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
        }

        Console.WriteLine($"Показано записей: {shown} из {total}.");
    }

    private static TableKind? ChooseTable(string title)
    {
        Console.WriteLine(title);
        Console.WriteLine("1. Движение товаров");
        Console.WriteLine("2. Товар");
        Console.WriteLine("3. Магазин");
        Console.WriteLine("0. Назад");

        int choice = InputReader.ReadInt("Выберите таблицу", 0, 3);

        return choice switch
        {
            1 => TableKind.Movements,
            2 => TableKind.Products,
            3 => TableKind.Stores,
            _ => null,
        };
    }

    // ---------- 3. Удаление ----------

    private static void DeleteItem()
    {
        TableKind? table = ChooseTable("Из какой таблицы удалить запись?");

        if (table is null)
        {
            return;
        }

        OperationResult result;

        switch (table.Value)
        {
            case TableKind.Movements:
                {
                    int id = InputReader.ReadInt("ID операции", 1, MaxId);
                    result = ConfirmDelete($"операцию {id}") ? Helper.DeleteMovement(id) : Cancelled();
                    break;
                }

            case TableKind.Products:
                {
                    int article = InputReader.ReadInt("Артикул товара", 1, MaxId);
                    result = ConfirmDelete($"товар {article}") ? Helper.DeleteProduct(article) : Cancelled();
                    break;
                }

            default:
                {
                    string storeId = InputReader.ReadStoreId("ID магазина");
                    result = ConfirmDelete($"магазин {storeId}") ? Helper.DeleteStore(storeId) : Cancelled();
                    break;
                }
        }

        PrintResult(result);
        _isModified |= result.Success;
    }

    private static bool ConfirmDelete(string what)
    {
        return InputReader.ReadYesNo($"Удалить {what}?");
    }

    private static OperationResult Cancelled()
    {
        return OperationResult.Fail("Удаление отменено.");
    }

    // ---------- 4. Добавление ----------

    private static void AddItem()
    {
        TableKind? table = ChooseTable("В какую таблицу добавить запись?");

        if (table is null)
        {
            return;
        }

        OperationResult result = table.Value switch
        {
            TableKind.Movements => AddMovement(),
            TableKind.Products => AddProduct(),
            _ => AddStore(),
        };

        PrintResult(result);
        _isModified |= result.Success;
    }

    private static OperationResult AddMovement()
    {
        int id;

        while (true)
        {
            id = InputReader.ReadIntOrDefault("ID операции", 1, MaxId, Helper.NextMovementId());

            if (!Helper.MovementExists(id))
            {
                break;
            }

            InputReader.PrintError($"операция с ID {id} уже существует.");
        }

        DateTime date = InputReader.ReadDate("Дата операции");

        string storeId;

        while (true)
        {
            storeId = InputReader.ReadStoreId("ID магазина");

            if (Helper.StoreExists(storeId))
            {
                break;
            }

            InputReader.PrintError($"магазин {storeId} не найден.");
        }

        int article;

        while (true)
        {
            article = InputReader.ReadInt("Артикул товара", 1, MaxId);

            if (Helper.ProductExists(article))
            {
                break;
            }

            InputReader.PrintError($"товар с артикулом {article} не найден.");
        }

        int packs = InputReader.ReadInt("Количество упаковок, шт", 1, 100_000);

        string typeText = InputReader.ReadChoice(
            "Тип операции",
            new[] { OperationTypeExtensions.ReceiptText, OperationTypeExtensions.SaleText });

        OperationTypeExtensions.TryParse(typeText, out OperationType type);

        return Helper.AddMovement(new Movement(id, date, storeId, article, packs, type));
    }

    private static OperationResult AddProduct()
    {
        int article;

        while (true)
        {
            article = InputReader.ReadIntOrDefault("Артикул", 1, MaxId, Helper.NextArticle());

            if (!Helper.ProductExists(article))
            {
                break;
            }

            InputReader.PrintError($"товар с артикулом {article} уже существует.");
        }

        string department = InputReader.ReadChoice("Отдел", Helper.GetDepartments());
        string name = InputReader.ReadString("Наименование товара", maxLength: 80);
        string unit = InputReader.ReadChoice("Единица измерения", Helper.GetUnits());
        int quantity = InputReader.ReadInt("Количество в упаковке", 1, 1_000_000);
        decimal price = InputReader.ReadDecimal("Цена за упаковку, руб.", 0m, 10_000_000m);

        return Helper.AddProduct(new Product(article, department, name, unit, quantity, price));
    }

    private static OperationResult AddStore()
    {
        string id;

        while (true)
        {
            id = InputReader.ReadStoreId("ID магазина (например, M19)");

            if (!Helper.StoreExists(id))
            {
                break;
            }

            InputReader.PrintError($"магазин {id} уже существует.");
        }

        string district = InputReader.ReadString("Район", maxLength: 40);
        string address = InputReader.ReadString("Адрес", maxLength: 80);

        return Helper.AddStore(new Store(id, district, address));
    }

    // ---------- 5. Запросы ----------

    private static void RunQueriesMenu()
    {
        Console.WriteLine();
        Console.WriteLine("--- Запросы ---");
        Console.WriteLine("1. Товары отдела с ценой не ниже заданной (одна таблица, перечень)");
        Console.WriteLine("2. Количество проданных упаковок в районе за период (две таблицы, значение)");
        Console.WriteLine("3. Выручка магазинов от продаж товаров отдела за период (три таблицы, перечень)");
        Console.WriteLine("4. Объём (л) проданных жидких товаров на улице за период (три таблицы, значение)");
        Console.WriteLine("0. Назад");

        int choice = InputReader.ReadInt("Выберите запрос", 0, 4);

        switch (choice)
        {
            case 1:
                RunProductsQuery();
                break;
            case 2:
                RunDistrictPacksQuery();
                break;
            case 3:
                RunRevenueQuery();
                break;
            case 4:
                RunVolumeQuery();
                break;
        }
    }

    private static void RunProductsQuery()
    {
        string department = InputReader.ReadChoice("Отдел", Helper.GetDepartments());
        decimal minPrice = InputReader.ReadDecimal("Минимальная цена за упаковку, руб.", 0m, 10_000_000m);

        IReadOnlyList<Product> products = Helper.GetProductsByDepartment(department, minPrice);

        Console.WriteLine();
        Console.WriteLine($"Товары отдела «{department}» с ценой не ниже {minPrice:N2} руб.:");

        if (products.Count == 0)
        {
            Console.WriteLine("Ничего не найдено.");
            return;
        }

        Console.WriteLine(Product.Header);

        foreach (Product product in products)
        {
            Console.WriteLine(product);
        }

        Console.WriteLine($"Найдено: {products.Count}.");
    }

    private static void RunDistrictPacksQuery()
    {
        string district = InputReader.ReadChoice("Район", Helper.GetDistricts());
        (DateTime from, DateTime to) = ReadPeriod();

        long packs = Helper.CountSoldPacksByDistrict(district, from, to);

        Console.WriteLine();
        Console.WriteLine(
            $"Магазины района «{district}» продали за период {from:dd.MM.yyyy}–{to:dd.MM.yyyy}: {packs} упак.");
    }

    private static void RunRevenueQuery()
    {
        string department = InputReader.ReadChoice("Отдел", Helper.GetDepartments());
        (DateTime from, DateTime to) = ReadPeriod();

        IReadOnlyList<StoreRevenue> revenues = Helper.GetRevenueByStore(department, from, to);

        Console.WriteLine();
        Console.WriteLine(
            $"Выручка магазинов от продаж отдела «{department}» за {from:dd.MM.yyyy}–{to:dd.MM.yyyy}:");

        if (revenues.Count == 0)
        {
            Console.WriteLine("Продаж за этот период нет.");
            return;
        }

        Console.WriteLine(StoreRevenue.Header);

        foreach (StoreRevenue revenue in revenues)
        {
            Console.WriteLine(revenue);
        }
    }

    private static void RunVolumeQuery()
    {
        string fragment = InputReader.ReadString("Часть названия товара (например, шампун)", maxLength: 50);
        string street = InputReader.ReadString("Улица (например, Гагарина)", maxLength: 50);
        (DateTime from, DateTime to) = ReadPeriod();

        decimal volume = Helper.GetSoldVolumeInLiters(fragment, street, from, to);

        Console.WriteLine();
        Console.WriteLine(
            $"Объём проданных товаров «{fragment}» (мл) в магазинах на улице «{street}» " +
            $"за {from:dd.MM.yyyy}–{to:dd.MM.yyyy}: {volume:N3} л.");
        Console.WriteLine($"Целая часть: {decimal.Truncate(volume)}");
    }

    private static (DateTime From, DateTime To) ReadPeriod()
    {
        DateTime from = InputReader.ReadDate("Начало периода");
        DateTime to = InputReader.ReadDate("Конец периода (включительно)", from);

        return (from, to);
    }

    // ---------- 6. Сохранение ----------

    private static void SaveDatabase()
    {
        string defaultPath = _filePath ?? DefaultFileName;

        string input = InputReader.ReadString(
            $"Путь для сохранения .xls (Enter = {defaultPath})",
            allowEmpty: true,
            maxLength: 260).Trim('"');

        string path = string.IsNullOrWhiteSpace(input) ? defaultPath : input;

        Helper.SaveToExcel(path);

        _filePath = Path.GetFullPath(path);
        _isModified = false;

        Console.WriteLine($"Изменения сохранены в «{_filePath}».");
    }

    private static void PrintResult(OperationResult result)
    {
        Console.WriteLine(result.Success ? result.Message : $"Ошибка: {result.Message}");
    }
}
