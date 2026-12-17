namespace Lab6;

/// <summary>Пользователь прервал ввод, чтобы вернуться в меню.</summary>
public class InputCancelledException : Exception
{
}

/// <summary>Чтение данных с консоли с проверкой.</summary>
public static class InputReader
{
    /// <summary>Команда возврата в меню во время ввода.</summary>
    public const string CancelCommand = ":q";

    /// <summary>Запрашивает номер пункта меню.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="max">Наибольший номер пункта.</param>
    /// <returns>Число из диапазона [0; max].</returns>
    public static int ReadChoice(string prompt, int max)
    {
        // В меню команда отмены равносильна пункту «0».
        try
        {
            return ReadInt(prompt, 0, max);
        }
        catch (InputCancelledException)
        {
            return 0;
        }
    }

    /// <summary>Запрашивает целое число, пока не будет введено допустимое значение.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <param name="min">Минимально допустимое значение.</param>
    /// <param name="max">Максимально допустимое значение.</param>
    /// <returns>Число из диапазона [min; max].</returns>
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(ReadLine(prompt), out int value) && value >= min && value <= max)
            {
                return value;
            }

            ConsoleUi.Error($"введите целое число от {min} до {max}.");
        }
    }

    /// <summary>Запрашивает непустую строку.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Строка без пробелов по краям.</returns>
    public static string ReadText(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt).Trim();
            if (text.Length > 0)
            {
                return text;
            }

            ConsoleUi.Error("строка не должна быть пустой.");
        }
    }

    /// <summary>Выводит приглашение и читает строку.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённая строка.</returns>
    /// <exception cref="EndOfStreamException">Поток ввода закрыт.</exception>
    /// <exception cref="InputCancelledException">Введена команда возврата в меню.</exception>
    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string line = Console.ReadLine() ?? throw new EndOfStreamException("Ввод прерван.");
        return line.Trim() == CancelCommand ? throw new InputCancelledException() : line;
    }
}
