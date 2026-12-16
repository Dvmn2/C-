namespace Lab6;

/// <summary>Объект, способный мяукать.</summary>
public interface IMeowable
{
    /// <summary>Мяукает один раз. Имя метода задано условием.</summary>
    void meow();
}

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

/// <summary>Робот, умеющий мяукать.</summary>
public class Robot : IMeowable
{
    /// <summary>Издаёт электронное мяуканье.</summary>
    public void meow() => Console.WriteLine("Робот: бип-мяу!");
}

/// <summary>Обёртка, считающая мяуканья без изменения исходного объекта.</summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _target;

    /// <summary>Создаёт счётчик.</summary>
    /// <param name="target">Объект, мяуканья которого считаются.</param>
    public MeowCounter(IMeowable target)
    {
        ArgumentNullException.ThrowIfNull(target);
        _target = target;
    }

    /// <summary>Количество вызовов мяуканья.</summary>
    public int Count { get; private set; }

    /// <summary>Передаёт вызов объекту и увеличивает счётчик.</summary>
    public void meow()
    {
        _target.meow();
        Count++;
    }
}

/// <summary>Функции для работы с мяукающими объектами.</summary>
public static class Funs
{
    /// <summary>Вызывает мяуканье у каждого объекта.</summary>
    /// <param name="meowables">Набор мяукающих объектов.</param>
    public static void MeowsCare(params IMeowable[] meowables)
    {
        ArgumentNullException.ThrowIfNull(meowables);

        foreach (IMeowable meowable in meowables)
        {
            ArgumentNullException.ThrowIfNull(meowable);
            meowable.meow();
        }
    }
}
