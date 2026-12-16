namespace Lab6;

/// <summary>Чтение данных с консоли с проверкой.</summary>
public static class InputReader
{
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

            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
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

            Console.WriteLine("Ошибка: строка не должна быть пустой.");
        }
    }

    /// <summary>Выводит приглашение и читает строку.</summary>
    /// <param name="prompt">Приглашение к вводу.</param>
    /// <returns>Введённая строка.</returns>
    /// <exception cref="EndOfStreamException">Поток ввода закрыт.</exception>
    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException("Ввод прерван.");
    }
}
