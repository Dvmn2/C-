namespace Lab5.Models;

/// <summary>
/// Товар (таблица «Товар»).
/// </summary>
public class Product
{
    public Product(
        int article,
        string department,
        string name,
        string unit,
        int quantityInPack,
        decimal pricePerPack)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(article);
        ArgumentException.ThrowIfNullOrWhiteSpace(department);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(unit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantityInPack);
        ArgumentOutOfRangeException.ThrowIfNegative(pricePerPack);

        Article = article;
        Department = department.Trim();
        Name = name.Trim();
        Unit = unit.Trim();
        QuantityInPack = quantityInPack;
        PricePerPack = pricePerPack;
    }

    /// <summary>Заголовок таблицы для вывода в консоль.</summary>
    public static string Header =>
        $"{"Арт.",4} | {"Отдел",-18} | {"Наименование",-34} | {"В упаковке",12} | {"Цена, руб.",10}";

    /// <summary>Артикул (первичный ключ).</summary>
    public int Article { get; }

    /// <summary>Отдел.</summary>
    public string Department { get; }

    /// <summary>Наименование товара.</summary>
    public string Name { get; }

    /// <summary>Единица измерения (мл, грамм, шт).</summary>
    public string Unit { get; }

    /// <summary>Количество единиц измерения в одной упаковке.</summary>
    public int QuantityInPack { get; }

    /// <summary>Цена за упаковку, руб.</summary>
    public decimal PricePerPack { get; }

    public override string ToString()
    {
        string pack = $"{QuantityInPack,6} {Unit,-5}";
        return $"{Article,4} | {Department,-18} | {Name,-34} | {pack,12} | {PricePerPack,10:F2}";
    }
}
