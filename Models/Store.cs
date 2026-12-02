namespace Lab5.Models;

/// <summary>
/// Магазин (таблица «Магазин»).
/// </summary>
public class Store
{
    public Store(string id, string district, string address)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(district);
        ArgumentException.ThrowIfNullOrWhiteSpace(address);

        Id = id.Trim().ToUpperInvariant();
        District = district.Trim();
        Address = address.Trim();
    }

    /// <summary>Заголовок таблицы для вывода в консоль.</summary>
    public static string Header => $"{"ID",-7} | {"Район",-12} | Адрес";

    /// <summary>Код магазина (первичный ключ), например M1.</summary>
    public string Id { get; }

    /// <summary>Район города.</summary>
    public string District { get; }

    /// <summary>Адрес магазина.</summary>
    public string Address { get; }

    public override string ToString()
    {
        return $"{Id,-7} | {District,-12} | {Address}";
    }
}
