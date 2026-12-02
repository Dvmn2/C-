namespace Lab5.Models;

/// <summary>
/// Результат запроса: выручка магазина.
/// </summary>
public class StoreRevenue
{
    public StoreRevenue(string storeId, string address, decimal revenue)
    {
        StoreId = storeId;
        Address = address;
        Revenue = revenue;
    }

    /// <summary>Заголовок таблицы для вывода в консоль.</summary>
    public static string Header => $"{"Магазин",-7} | {"Адрес",-24} | {"Выручка, руб.",15}";

    public string StoreId { get; }

    public string Address { get; }

    public decimal Revenue { get; }

    public override string ToString()
    {
        return $"{StoreId,-7} | {Address,-24} | {Revenue,15:N2}";
    }
}
