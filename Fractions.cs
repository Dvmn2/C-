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

/// <summary>Дробь с положительным знаменателем.</summary>
public class Fraction : IFraction, ICloneable
{
    /// <summary>Создаёт дробь. Знак знаменателя переносится в числитель.</summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель, не равный нулю.</param>
    /// <exception cref="ArgumentException">Знаменатель равен нулю.</exception>
    /// <exception cref="OverflowException">Нельзя изменить знак без переполнения.</exception>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
        }

        Numerator = denominator < 0 ? checked(-numerator) : numerator;
        Denominator = denominator < 0 ? checked(-denominator) : denominator;
    }

    /// <summary>Числитель.</summary>
    public int Numerator { get; private set; }

    /// <summary>Знаменатель, всегда положительный.</summary>
    public int Denominator { get; private set; }

    /// <summary>Сложение дробей.</summary>
    /// <param name="a">Первая дробь.</param>
    /// <param name="b">Вторая дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator +(Fraction a, Fraction b) => Create(
        checked(((long)a.Numerator * b.Denominator) + ((long)b.Numerator * a.Denominator)),
        (long)a.Denominator * b.Denominator);

    /// <summary>Вычитание дробей.</summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator -(Fraction a, Fraction b) => Create(
        checked(((long)a.Numerator * b.Denominator) - ((long)b.Numerator * a.Denominator)),
        (long)a.Denominator * b.Denominator);

    /// <summary>Умножение дробей.</summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator *(Fraction a, Fraction b) =>
        Create((long)a.Numerator * b.Numerator, (long)a.Denominator * b.Denominator);

    /// <summary>Деление дробей.</summary>
    /// <param name="a">Делимое.</param>
    /// <param name="b">Делитель.</param>
    /// <returns>Новая дробь.</returns>
    /// <exception cref="DivideByZeroException">Делитель равен нулю.</exception>
    public static Fraction operator /(Fraction a, Fraction b) =>
        Create((long)a.Numerator * b.Denominator, (long)a.Denominator * b.Numerator);

    /// <summary>Сложение дроби и числа.</summary>
    /// <param name="a">Дробь.</param>
    /// <param name="b">Число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator +(Fraction a, int b) => a + new Fraction(b, 1);

    /// <summary>Вычитание числа из дроби.</summary>
    /// <param name="a">Дробь.</param>
    /// <param name="b">Число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator -(Fraction a, int b) => a - new Fraction(b, 1);

    /// <summary>Умножение дроби на число.</summary>
    /// <param name="a">Дробь.</param>
    /// <param name="b">Число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator *(Fraction a, int b) => a * new Fraction(b, 1);

    /// <summary>Деление дроби на число.</summary>
    /// <param name="a">Дробь.</param>
    /// <param name="b">Число, не равное нулю.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator /(Fraction a, int b) => a / new Fraction(b, 1);

    /// <inheritdoc/>
    public virtual double GetValue() => (double)Numerator / Denominator;

    /// <inheritdoc/>
    public virtual void SetNumerator(int numerator) => Numerator = numerator;

    /// <inheritdoc/>
    public virtual void SetDenominator(int denominator)
    {
        // Конструктор выполняет проверку и нормализацию знака.
        var checkedFraction = new Fraction(Numerator, denominator);
        Numerator = checkedFraction.Numerator;
        Denominator = checkedFraction.Denominator;
    }

    /// <summary>Создаёт копию дроби.</summary>
    /// <returns>Новый объект с теми же значениями.</returns>
    public virtual object Clone() => new Fraction(Numerator, Denominator);

    /// <summary>Сравнивает дроби по числителю и знаменателю.</summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns>true, если значения полей совпадают.</returns>
    public override bool Equals(object? obj) =>
        obj is Fraction other && Numerator == other.Numerator && Denominator == other.Denominator;

    /// <summary>Хеш-код. Не изменяйте дробь, пока она лежит в хеш-коллекции.</summary>
    /// <returns>Хеш-код по числителю и знаменателю.</returns>
    public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

    /// <summary>Строковое представление.</summary>
    /// <returns>Строка «числитель/знаменатель».</returns>
    public override string ToString() => $"{Numerator}/{Denominator}";

    /// <summary>Создаёт сокращённую дробь — результат операции.</summary>
    /// <param name="numerator">Числитель.</param>
    /// <param name="denominator">Знаменатель.</param>
    /// <returns>Сокращённая дробь.</returns>
    private static Fraction Create(long numerator, long denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Деление на нулевую дробь.");
        }

        long a = Math.Abs(numerator);
        long b = Math.Abs(denominator);
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        long sign = denominator < 0 ? -1 : 1;
        return new Fraction(
            checked((int)(sign * numerator / a)),
            checked((int)(sign * denominator / a)));
    }
}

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
