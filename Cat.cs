namespace Lab6;

/// <summary>Кот.</summary>
public class Cat : IMeowable
{
    /// <summary>Создаёт кота.</summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>Имя кота.</summary>
    public string Name { get; }

    /// <summary>Мяукает один раз.</summary>
    public void meow() => meow(1);

    /// <summary>Мяукает заданное число раз одной фразой.</summary>
    /// <param name="count">Количество «мяу», больше нуля.</param>
    public void meow(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        Console.WriteLine($"{Name}: {string.Join("-", Enumerable.Repeat("мяу", count))}!");
    }

    /// <summary>Возвращает текстовую форму кота.</summary>
    /// <returns>Строка «кот: Имя».</returns>
    public override string ToString() => $"кот: {Name}";
}
