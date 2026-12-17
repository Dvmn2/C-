namespace Lab6;

/// <summary>Дробь, кэширующая вещественное значение.</summary>
public class CachedFraction : Fraction
{
    private double? _cache;

    /// <summary>Создаёт кэширующую дробь.</summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель.</param>
    public CachedFraction(int numerator, int denominator)
        : base(numerator, denominator)
    {
    }

    /// <summary>Возвращает значение из кэша, при пустом кэше вычисляет его.</summary>
    /// <returns>Значение дроби.</returns>
    public override double GetValue()
    {
        if (_cache is null)
        {
            Console.WriteLine("  (вычисление значения)");
            _cache = base.GetValue();
        }

        return _cache.Value;
    }

    /// <inheritdoc/>
    public override void SetNumerator(int numerator)
    {
        base.SetNumerator(numerator);
        _cache = null;
    }

    /// <inheritdoc/>
    public override void SetDenominator(int denominator)
    {
        base.SetDenominator(denominator);
        _cache = null;
    }

    /// <inheritdoc/>
    public override object Clone() => new CachedFraction(Numerator, Denominator);
}
