using System.Text;

namespace Lab6;

/// <summary>Точка входа и демонстрация заданий.</summary>
internal static class Program
{
    /// <summary>Запускает все задания по очереди.</summary>
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (OperatingSystem.IsWindows())
        {
            Console.InputEncoding = Encoding.Unicode;
        }

        RunCalculator();
        RunExtensions();
        RunAnonymousTypes();
        RunCats();
        RunFractions();
    }

    /// <summary>Задание 1: делегаты.</summary>
    private static void RunCalculator()
    {
        Console.WriteLine("=== Задание 1. Калькулятор ===");
        int a = InputReader.ReadInt("a = ");
        int b = InputReader.ReadInt("b = ");
        MathOperation add = Calculator.Add;
        MathOperation subtract = Calculator.Subtract;
        MathOperation multiply = Calculator.Multiply;

        try
        {
            Console.WriteLine("Задача 1. Вызов делегатов:");
            Console.WriteLine($"{a} + {b} = {add(a, b)}");
            Console.WriteLine($"{a} - {b} = {subtract(a, b)}");
            Console.WriteLine($"{a} * {b} = {multiply(a, b)}");

            Console.WriteLine("Задача 2. Делегат как параметр:");
            Console.WriteLine($"Сумма: {Calculator.Calculate(a, b, Calculator.Add)}");
            Console.WriteLine($"Разность: {Calculator.Calculate(a, b, Calculator.Subtract)}");
            Console.WriteLine($"Произведение: {Calculator.Calculate(a, b, Calculator.Multiply)}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Ошибка: результат выходит за пределы int.");
        }
    }

    /// <summary>Задание 2: расширяющие методы.</summary>
    private static void RunExtensions()
    {
        Console.WriteLine("\n=== Задание 2. Расширяющие методы ===");
        string text = InputReader.ReadText("Строка: ");
        Console.WriteLine($"Палиндром: {(text.IsPalindrome() ? "да" : "нет")}");

        int count = InputReader.ReadInt("Количество чисел: ", 1, 100);
        var numbers = new List<int>();
        for (int i = 0; i < count; i++)
        {
            numbers.Add(InputReader.ReadInt($"Число {i + 1}: "));
        }

        Console.WriteLine($"Сумма чётных: {numbers.SumEven()}");
    }

    /// <summary>Задание 3: анонимные типы.</summary>
    private static void RunAnonymousTypes()
    {
        Console.WriteLine("\n=== Задание 3. Анонимные типы ===");
        var book = new Book(
            InputReader.ReadText("Название: "),
            InputReader.ReadText("Автор: "),
            InputReader.ReadInt("Год: ", 1, DateTime.Now.Year));
        var shortBook = new { book.Title, book.Author };
        Console.WriteLine($"Title: {shortBook.Title}, Author: {shortBook.Author}");

        var points = Enumerable.Range(0, 5)
            .Select(_ => new { X = Random.Shared.Next(-100, 101), Y = Random.Shared.Next(-100, 101) })
            .ToArray();
        foreach (var point in points)
        {
            Console.WriteLine($"X = {point.X}, Y = {point.Y}");
        }
    }

    /// <summary>Задание 4: коты.</summary>
    private static void RunCats()
    {
        Console.WriteLine("\n=== Задание 4. Кот ===");
        var barsik = new Cat("Барсик");
        Console.WriteLine(barsik);
        barsik.meow();
        barsik.meow(3);

        Console.WriteLine("Интерфейс мяуканья:");
        Funs.MeowsCare(barsik, new Cat(InputReader.ReadText("Имя второго кота: ")), new Robot());

        Console.WriteLine("Подсчёт мяуканий:");
        var counter = new MeowCounter(barsik);
        Funs.MeowsCare(counter, counter, counter, counter, counter);
        Console.WriteLine($"Количество мяуканий кота: {counter.Count}");
    }

    /// <summary>Задание 5: дроби.</summary>
    private static void RunFractions()
    {
        Console.WriteLine("\n=== Задание 5. Дроби ===");
        try
        {
            Fraction f1 = ReadFraction("f1");
            Fraction f2 = ReadFraction("f2");
            Fraction f3 = ReadFraction("f3");
            while (f3.Numerator == 0)
            {
                Console.WriteLine("Ошибка: f3 используется как делитель и не может быть нулём.");
                f3 = ReadFraction("f3");
            }

            const int Number = 2;
            Print(f1, "+", f2, f1 + f2);
            Print(f1, "-", f2, f1 - f2);
            Print(f1, "*", f2, f1 * f2);
            Print(f1, "/", f3, f1 / f3);
            Print(f1, "+", Number, f1 + Number);
            Print(f1, "-", Number, f1 - Number);
            Print(f1, "*", Number, f1 * Number);
            Print(f1, "/", Number, f1 / Number);
            Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {((f1 + f2) / f3) - 5}");

            var clone = (Fraction)f1.Clone();
            Console.WriteLine($"Клон: {clone}; Equals: {f1.Equals(clone)}; тот же объект: {ReferenceEquals(f1, clone)}");
            Console.WriteLine($"{f1} равна {f2}: {f1.Equals(f2)}");

            var cached = new CachedFraction(f1.Numerator, f1.Denominator);
            Console.WriteLine($"Значение: {cached.GetValue()}");
            Console.WriteLine($"Повторно: {cached.GetValue()}");
            cached.SetNumerator(7);
            Console.WriteLine($"Новый числитель, {cached} = {cached.GetValue()}");
            cached.SetDenominator(-4);
            Console.WriteLine($"Новый знаменатель, {cached} = {cached.GetValue()}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Ошибка: значение дроби выходит за пределы int.");
        }
    }

    /// <summary>Читает дробь с консоли.</summary>
    /// <param name="name">Имя дроби.</param>
    /// <returns>Новая дробь.</returns>
    private static Fraction ReadFraction(string name)
    {
        // Крайнее значение int.MinValue исключено: у него нет положительной пары.
        int numerator = InputReader.ReadInt($"{name}, числитель: ", -int.MaxValue);
        int denominator = InputReader.ReadInt($"{name}, знаменатель: ", -int.MaxValue);
        while (denominator == 0)
        {
            Console.WriteLine("Ошибка: знаменатель не может быть нулём.");
            denominator = InputReader.ReadInt($"{name}, знаменатель: ", -int.MaxValue);
        }

        return new Fraction(numerator, denominator);
    }

    /// <summary>Выводит пример операции.</summary>
    /// <param name="left">Левый операнд.</param>
    /// <param name="sign">Знак операции.</param>
    /// <param name="right">Правый операнд.</param>
    /// <param name="result">Результат.</param>
    private static void Print(Fraction left, string sign, object right, Fraction result) =>
        Console.WriteLine($"{left} {sign} {right} = {result}");
}
