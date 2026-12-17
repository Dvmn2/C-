namespace Lab6;

/// <summary>Получение вещественного значения и изменение частей дроби.</summary>
public interface IFraction
{
    /// <summary>Возвращает вещественное значение.</summary>
    /// <returns>Значение дроби.</returns>
    double GetValue();

    /// <summary>Устанавливает числитель.</summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(int numerator);

    /// <summary>Устанавливает знаменатель.</summary>
    /// <param name="denominator">Новый знаменатель, не равный нулю.</param>
    void SetDenominator(int denominator);
}
