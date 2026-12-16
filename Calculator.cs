namespace Lab6;

/// <summary>Операция над двумя целыми числами.</summary>
/// <param name="a">Первое число.</param>
/// <param name="b">Второе число.</param>
/// <returns>Результат операции.</returns>
public delegate int MathOperation(int a, int b);

/// <summary>Арифметические операции.</summary>
public static class Calculator
{
    /// <summary>Складывает два числа.</summary>
    /// <param name="a">Первое слагаемое.</param>
    /// <param name="b">Второе слагаемое.</param>
    /// <returns>Сумма.</returns>
    /// <exception cref="OverflowException">Результат вне диапазона int.</exception>
    public static int Add(int a, int b) => checked(a + b);

    /// <summary>Вычитает второе число из первого.</summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность.</returns>
    /// <exception cref="OverflowException">Результат вне диапазона int.</exception>
    public static int Subtract(int a, int b) => checked(a - b);

    /// <summary>Умножает два числа.</summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение.</returns>
    /// <exception cref="OverflowException">Результат вне диапазона int.</exception>
    public static int Multiply(int a, int b) => checked(a * b);

    /// <summary>Выполняет переданную операцию.</summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <param name="op">Делегат операции.</param>
    /// <returns>Результат операции.</returns>
    public static int Calculate(int a, int b, MathOperation op)
    {
        ArgumentNullException.ThrowIfNull(op);
        return op(a, b);
    }
}
