using System.Text;

namespace Lab6;

/// <summary>Точка входа, меню и демонстрация заданий.</summary>
internal static class Program
{
    /// <summary>Настраивает консоль и показывает главное меню.</summary>
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (OperatingSystem.IsWindows())
        {
            Console.InputEncoding = Encoding.Unicode;
        }

        try
        {
            ShowMainMenu();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nВвод закрыт, программа завершена.");
        }
    }

    /// <summary>Главное меню: выбор задания.</summary>
    private static void ShowMainMenu()
    {
        while (true)
        {
            int choice = ConsoleUi.Menu(
                "Лабораторная работа №6",
                "Выход",
                "Делегаты (калькулятор)",
                "Расширяющие методы",
                "Анонимные типы",
                "Коты",
                "Дроби");

            switch (choice)
            {
                case 1:
                    ShowTaskMenu(
                        "Задание 1. Делегаты",
                        ("Базовый делегат", RunBasicDelegate),
                        ("Делегат как параметр", RunDelegateParameter));
                    break;
                case 2:
                    ShowTaskMenu(
                        "Задание 2. Расширяющие методы",
                        ("Палиндром", RunPalindrome),
                        ("Сумма чётных чисел", RunSumEven));
                    break;
                case 3:
                    ShowTaskMenu(
                        "Задание 3. Анонимные типы",
                        ("Книга: название и автор", RunBook),
                        ("Массив случайных точек", RunPoints));
                    break;
                case 4:
                    ShowTaskMenu(
                        "Задание 4. Коты",
                        ("Кот мяукает", RunCatMeow),
                        ("Интерфейс «Мяуканье»", RunMeowInterface),
                        ("Количество мяуканий", RunMeowCounter));
                    break;
                case 5:
                    ShowTaskMenu(
                        "Задание 5. Дроби",
                        ("Операции с дробями", RunFractionOperations),
                        ("Сравнение дробей", RunFractionComparison),
                        ("Клонирование дроби", RunFractionClone),
                        ("Кэширование значения", RunCachedFraction));
                    break;
                default:
                    return;
            }
        }
    }

    /// <summary>Меню задач внутри одного задания.</summary>
    /// <param name="title">Название задания.</param>
    /// <param name="tasks">Названия задач и методы, которые их выполняют.</param>
    private static void ShowTaskMenu(string title, params (string Name, Action Run)[] tasks)
    {
        string[] names = tasks.Select(task => task.Name).ToArray();
        int choice;
        while ((choice = ConsoleUi.Menu(title, "Назад", names)) != 0)
        {
            RunTask(tasks[choice - 1].Name, tasks[choice - 1].Run);
        }
    }

    /// <summary>Выполняет задачу, пока пользователь хочет её повторять.</summary>
    /// <param name="name">Название задачи.</param>
    /// <param name="run">Метод задачи.</param>
    private static void RunTask(string name, Action run)
    {
        do
        {
            ConsoleUi.Header(name);
            ConsoleUi.Hint($"Чтобы прервать ввод и вернуться в меню, введите {InputReader.CancelCommand}\n");

            try
            {
                run();
            }
            catch (InputCancelledException)
            {
                return;
            }
            catch (OverflowException)
            {
                ConsoleUi.Error("результат выходит за пределы int.");
            }
            catch (DivideByZeroException ex)
            {
                ConsoleUi.Error(ex.Message);
            }

            Console.WriteLine("\n  1. Повторить\n  0. Назад");
        }
        while (InputReader.ReadChoice("Ваш выбор: ", 1) == 1);
    }

    /// <summary>Задание 1, задача 1: вызов делегатов.</summary>
    private static void RunBasicDelegate()
    {
        int a = InputReader.ReadInt("a = ");
        int b = InputReader.ReadInt("b = ");
        MathOperation add = Calculator.Add;
        MathOperation subtract = Calculator.Subtract;
        MathOperation multiply = Calculator.Multiply;

        Console.WriteLine($"{a} + {b} = {add(a, b)}");
        Console.WriteLine($"{a} - {b} = {subtract(a, b)}");
        Console.WriteLine($"{a} * {b} = {multiply(a, b)}");
    }

    /// <summary>Задание 1, задача 2: делегат как параметр.</summary>
    private static void RunDelegateParameter()
    {
        int a = InputReader.ReadInt("a = ");
        int b = InputReader.ReadInt("b = ");
        Console.WriteLine("\nОперация:\n  1. Сложение\n  2. Вычитание\n  3. Умножение");
        int choice = InputReader.ReadInt("Ваш выбор: ", 1, 3);

        (string sign, MathOperation operation) = choice switch
        {
            1 => ("+", new MathOperation(Calculator.Add)),
            2 => ("-", new MathOperation(Calculator.Subtract)),
            _ => ("*", new MathOperation(Calculator.Multiply)),
        };

        Console.WriteLine($"{a} {sign} {b} = {Calculator.Calculate(a, b, operation)}");
    }

    /// <summary>Задание 2, задача 1: палиндром.</summary>
    private static void RunPalindrome()
    {
        string text = InputReader.ReadText("Строка: ");
        Console.WriteLine($"Палиндром: {(text.IsPalindrome() ? "да" : "нет")}");
    }

    /// <summary>Задание 2, задача 2: сумма чётных.</summary>
    private static void RunSumEven()
    {
        int count = InputReader.ReadInt("Количество чисел (1–100): ", 1, 100);
        var numbers = new List<int>();
        for (int i = 0; i < count; i++)
        {
            numbers.Add(InputReader.ReadInt($"Число {i + 1}: "));
        }

        Console.WriteLine($"Сумма чётных: {numbers.SumEven()}");
    }

    /// <summary>Задание 3, задача 1: анонимный тип из объекта.</summary>
    private static void RunBook()
    {
        var book = new Book(
            InputReader.ReadText("Название: "),
            InputReader.ReadText("Автор: "),
            InputReader.ReadInt("Год: ", 1, DateTime.Now.Year));
        var shortBook = new { book.Title, book.Author };
        Console.WriteLine($"Title: {shortBook.Title}, Author: {shortBook.Author}");
    }

    /// <summary>Задание 3, задача 2: массив анонимных типов.</summary>
    private static void RunPoints()
    {
        var points = Enumerable.Range(0, 5)
            .Select(_ => new { X = Random.Shared.Next(-100, 101), Y = Random.Shared.Next(-100, 101) })
            .ToArray();
        foreach (var point in points)
        {
            Console.WriteLine($"X = {point.X}, Y = {point.Y}");
        }
    }

    /// <summary>Задание 4, задача 1: кот мяукает.</summary>
    private static void RunCatMeow()
    {
        var cat = new Cat(InputReader.ReadText("Имя кота: "));
        int count = InputReader.ReadInt("Сколько раз мяукнуть подряд (1–100): ", 1, 100);
        Console.WriteLine(cat);
        cat.meow();
        cat.meow(count);
    }

    /// <summary>Задание 4, задача 2: интерфейс мяуканья.</summary>
    private static void RunMeowInterface()
    {
        var first = new Cat(InputReader.ReadText("Имя первого кота: "));
        var second = new Cat(InputReader.ReadText("Имя второго кота: "));
        Funs.MeowsCare(first, second, new Robot());
    }

    /// <summary>Задание 4, задача 3: подсчёт мяуканий.</summary>
    private static void RunMeowCounter()
    {
        var counter = new MeowCounter(new Cat(InputReader.ReadText("Имя кота: ")));
        int count = InputReader.ReadInt("Сколько раз передать кота в метод (1–100): ", 1, 100);
        Funs.MeowsCare(Enumerable.Repeat<IMeowable>(counter, count).ToArray());
        Console.WriteLine($"Количество мяуканий кота: {counter.Count}");
    }

    /// <summary>Задание 5, задача 1: операции с дробями.</summary>
    private static void RunFractionOperations()
    {
        Fraction f1 = ReadFraction("f1");
        Fraction f2 = ReadFraction("f2");
        Fraction f3 = ReadFraction("f3");
        while (f3.Numerator == 0)
        {
            ConsoleUi.Error("f3 используется как делитель и не может быть нулём.");
            f3 = ReadFraction("f3");
        }

        int number = InputReader.ReadInt("Целое число для операций (не 0): ", -int.MaxValue);
        while (number == 0)
        {
            ConsoleUi.Error("на это число выполняется деление, введите не 0.");
            number = InputReader.ReadInt("Целое число для операций (не 0): ", -int.MaxValue);
        }

        Console.WriteLine();
        Print(f1, "+", f2, f1 + f2);
        Print(f1, "-", f2, f1 - f2);
        Print(f1, "*", f2, f1 * f2);
        Print(f1, "/", f3, f1 / f3);
        Print(f1, "+", number, f1 + number);
        Print(f1, "-", number, f1 - number);
        Print(f1, "*", number, f1 * number);
        Print(f1, "/", number, f1 / number);
        Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {((f1 + f2) / f3) - 5}");
    }

    /// <summary>Задание 5, задача 2: сравнение дробей.</summary>
    private static void RunFractionComparison()
    {
        Fraction f1 = ReadFraction("f1");
        Fraction f2 = ReadFraction("f2");
        Console.WriteLine($"{f1} равна {f2}: {(f1.Equals(f2) ? "да" : "нет")}");
    }

    /// <summary>Задание 5, задача 3: клонирование.</summary>
    private static void RunFractionClone()
    {
        Fraction original = ReadFraction("f");
        var clone = (Fraction)original.Clone();
        Console.WriteLine($"Клон: {clone}");
        Console.WriteLine($"Equals: {original.Equals(clone)}; тот же объект: {ReferenceEquals(original, clone)}");
    }

    /// <summary>Задание 5, задача 4: кэширование значения.</summary>
    private static void RunCachedFraction()
    {
        Fraction source = ReadFraction("f");
        var cached = new CachedFraction(source.Numerator, source.Denominator);

        while (true)
        {
            Console.WriteLine($"\nДробь: {cached}");
            Console.WriteLine("  1. Получить значение\n  2. Изменить числитель\n  3. Изменить знаменатель\n  0. Закончить");

            switch (InputReader.ReadChoice("Ваш выбор: ", 3))
            {
                case 1:
                    Console.WriteLine($"Значение: {cached.GetValue()}");
                    break;
                case 2:
                    cached.SetNumerator(InputReader.ReadInt("Новый числитель: ", -int.MaxValue));
                    break;
                case 3:
                    int denominator = InputReader.ReadInt("Новый знаменатель: ", -int.MaxValue);
                    if (denominator == 0)
                    {
                        ConsoleUi.Error("знаменатель не может быть нулём.");
                    }
                    else
                    {
                        cached.SetDenominator(denominator);
                    }

                    break;
                default:
                    return;
            }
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
            ConsoleUi.Error("знаменатель не может быть нулём.");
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
