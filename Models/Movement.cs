namespace Lab5.Models;

/// <summary>
/// Запись о движении товара (таблица «Движение товаров»).
/// </summary>
public class Movement
{
    public Movement(
        int id,
        DateTime date,
        string storeId,
        int article,
        int packsCount,
        OperationType operationType)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(storeId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(article);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(packsCount);

        Id = id;
        Date = date.Date;
        StoreId = storeId.Trim().ToUpperInvariant();
        Article = article;
        PacksCount = packsCount;
        OperationType = operationType;
    }

    /// <summary>Заголовок таблицы для вывода в консоль.</summary>
    public static string Header =>
        $"{"ID",5} | {"Дата",-10} | {"Магазин",-7} | {"Арт.",4} | {"Упак.",6} | {"Тип операции",-12}";

    /// <summary>Номер операции (первичный ключ).</summary>
    public int Id { get; }

    /// <summary>Дата операции.</summary>
    public DateTime Date { get; }

    /// <summary>Код магазина (внешний ключ).</summary>
    public string StoreId { get; }

    /// <summary>Артикул товара (внешний ключ).</summary>
    public int Article { get; }

    /// <summary>Количество упаковок, шт.</summary>
    public int PacksCount { get; }

    /// <summary>Тип операции.</summary>
    public OperationType OperationType { get; }

    public override string ToString()
    {
        return $"{Id,5} | {Date:dd.MM.yyyy} | {StoreId,-7} | {Article,4} | {PacksCount,6} | " +
            $"{OperationType.ToDisplayString(),-12}";
    }
}
