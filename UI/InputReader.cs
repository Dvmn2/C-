using System.Globalization;

namespace Lab5.UI;

/// <summary>
/// Ввод данных с консоли с проверкой корректности. При ошибке запрос повторяется.
/// </summary>
public static class InputReader
{
    private const int MaxIdLength = 10;

    private static readonly string[] DateFormats = { "dd.MM.yyyy", "d.M.yyyy" };

    private static readonly DateTime MinDate = new(1900, 1, 1);

    private static readonly DateTime MaxDate = new(2100, 12, 31);

    /// <summary>
    /// Читает строку из консоли. Если ввод закрыт, выбрасывает <see cref="EndOfStreamException"/>.
    /// </summary>
    public static string ReadLine()
    {
        string? line = Console.ReadLine();

        return line ?? throw new EndOfStreamException("Ввод данных завершён.");
    }

    public static string ReadString(string prompt, bool allowEmpty = false, int maxLength = 100)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = ReadLine().Trim();

            if (value.Length == 0 && !allowEmpty)
            {
                PrintError("значение не может быть пустым.");
                continue;
            }

            if (value.Length > maxLength)
            {
                PrintError($"длина не должна превышать {maxLength} символов.");
                continue;
            }

            return value;
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");

            if (TryParseInt(ReadLine(), min, max, out int result))
            {
                return result;
            }
        }
    }

    /// <summary>
    /// Читает целое число; пустой ввод означает значение по умолчанию.
    /// </summary>
    public static int ReadIntOrDefault(string prompt, int min, int max, int defaultValue)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}, Enter = {defaultValue}]: ");
            string line = ReadLine();

            if (string.IsNullOrWhiteSpace(line))
            {
                return defaultValue;
            }

            if (TryParseInt(line, min, max, out int result))
            {
                return result;
            }
        }
    }

    public static decimal ReadDecimal(string prompt, decimal min, decimal max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string value = ReadLine().Trim().Replace(',', '.');

            if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
            {
                PrintError("введите число (например, 150 или 149.90).");
                continue;
            }

            if (result < min || result > max)
            {
                PrintError($"число должно быть от {min} до {max}.");
                continue;
            }

            return result;
        }
    }

    public static DateTime ReadDate(string prompt)
    {
        return ReadDate(prompt, MinDate);
    }

    public static DateTime ReadDate(string prompt, DateTime minDate)
    {
        while (true)
        {
            Console.Write($"{prompt} (дд.мм.гггг): ");
            string value = ReadLine().Trim();

            if (!DateTime.TryParseExact(
                value,
                DateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime result))
            {
                PrintError("неверный формат или несуществующая дата. Пример: 14.07.2023.");
                continue;
            }

            if (result < minDate || result > MaxDate)
            {
                PrintError($"дата должна быть в диапазоне {minDate:dd.MM.yyyy}–{MaxDate:dd.MM.yyyy}.");
                continue;
            }

            return result;
        }
    }

    /// <summary>
    /// Читает код магазина: буквы и цифры без пробелов, не длиннее 10 символов.
    /// </summary>
    public static string ReadStoreId(string prompt)
    {
        while (true)
        {
            string value = ReadString(prompt, maxLength: MaxIdLength);

            if (!value.All(char.IsLetterOrDigit))
            {
                PrintError("код может содержать только буквы и цифры (например, M19).");
                continue;
            }

            return value.ToUpperInvariant();
        }
    }

    /// <summary>
    /// Предлагает выбрать один вариант из списка по номеру.
    /// </summary>
    public static string ReadChoice(string prompt, IReadOnlyList<string> options)
    {
        if (options.Count == 0)
        {
            throw new InvalidOperationException("Нет вариантов для выбора.");
        }

        Console.WriteLine($"{prompt}:");

        for (int i = 0; i < options.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {options[i]}");
        }

        int number = ReadInt("Номер варианта", 1, options.Count);

        return options[number - 1];
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (д/н): ");
            string value = ReadLine().Trim().ToLowerInvariant();

            switch (value)
            {
                case "д":
                case "да":
                case "y":
                case "yes":
                    return true;
                case "н":
                case "нет":
                case "n":
                case "no":
                    return false;
                default:
                    PrintError("введите «д» или «н».");
                    break;
            }
        }
    }

    public static void PrintError(string message)
    {
        Console.WriteLine($"Ошибка: {message}");
    }

    private static bool TryParseInt(string text, int min, int max, out int result)
    {
        if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
        {
            PrintError("введите целое число.");
            return false;
        }

        if (result < min || result > max)
        {
            PrintError($"число должно быть от {min} до {max}.");
            return false;
        }

        return true;
    }
}
