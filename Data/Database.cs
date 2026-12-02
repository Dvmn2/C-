using Lab5.Models;

namespace Lab5.Data;

/// <summary>
/// База данных «Продукты» в памяти: три таблицы.
/// </summary>
public class Database
{
    public List<Movement> Movements { get; } = new();

    public List<Product> Products { get; } = new();

    public List<Store> Stores { get; } = new();
}
