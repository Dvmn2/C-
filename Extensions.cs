namespace Lab6;

/// <summary>Расширяющие методы.</summary>
public static class Extensions
{
    /// <summary>Проверяет, является ли строка палиндромом (с учётом регистра и всех символов).</summary>
    /// <param name="text">Проверяемая строка.</param>
    /// <returns>true, если строка читается одинаково в обе стороны.</returns>
    public static bool IsPalindrome(this string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        for (int left = 0, right = text.Length - 1; left < right; left++, right--)
        {
            if (text[left] != text[right])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Считает сумму чётных элементов списка.</summary>
    /// <param name="numbers">Список чисел.</param>
    /// <returns>Сумма чётных чисел (long, чтобы избежать переполнения).</returns>
    public static long SumEven(this List<int> numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        long sum = 0;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        return sum;
    }
}
