namespace Lab6;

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
