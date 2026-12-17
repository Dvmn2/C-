namespace Lab6;

/// <summary>Оформление консоли и меню.</summary>
public static class ConsoleUi
{
    /// <summary>Очищает экран и выводит заголовок.</summary>
    /// <param name="title">Текст заголовка.</param>
    public static void Header(string title)
    {
        // При перенаправленном выводе очищать нечего.
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        string line = new('=', title.Length + 4);
        WriteColored($"{line}\n  {title}\n{line}", ConsoleColor.Cyan);
    }

    /// <summary>Показывает меню и ждёт выбора.</summary>
    /// <param name="title">Заголовок меню.</param>
    /// <param name="backText">Подпись пункта с номером 0.</param>
    /// <param name="items">Пункты меню, нумеруются с 1.</param>
    /// <returns>Номер выбранного пункта, 0 — назад или выход.</returns>
    public static int Menu(string title, string backText, params string[] items)
    {
        Header(title);
        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {items[i]}");
        }

        Console.WriteLine($"  0. {backText}\n");
        return InputReader.ReadChoice("Ваш выбор: ", items.Length);
    }

    /// <summary>Выводит сообщение об ошибке.</summary>
    /// <param name="message">Текст ошибки.</param>
    public static void Error(string message) => WriteColored($"Ошибка: {message}", ConsoleColor.Red);

    /// <summary>Выводит подсказку.</summary>
    /// <param name="message">Текст подсказки.</param>
    public static void Hint(string message) => WriteColored(message, ConsoleColor.DarkGray);

    /// <summary>Выводит строку цветом и возвращает прежние цвета.</summary>
    /// <param name="text">Текст.</param>
    /// <param name="color">Цвет.</param>
    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
