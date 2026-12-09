internal class Program
{
    static void Main(string[] args)
    {
        string? choice = null;

        while (choice != "0")
        {
            PrintMenu();
            choice = Console.ReadLine()?.Trim();

            if (choice == "0")
            {
                Console.WriteLine("Выход.");
                return;
            }

            switch (choice)
            {
                case "1":
                    RunTask1();
                    break;

                case "2":
                    RunTask2();
                    break;

                case "3":
                    RunTask3();
                    break;

                case "4":
                    RunTask4();
                    break;

                case "5":
                    RunTask5();
                    break;

                default:
                    Console.WriteLine("Нет такого пункта. " +
                        "Введите число от 0 до 5.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("1. Задание 1");
        Console.WriteLine("2. Задание 2");
        Console.WriteLine("3. Задание 3");
        Console.WriteLine("4. Задание 4");
        Console.WriteLine("5. Задание 5");
        Console.WriteLine("0. Выход");
        Console.Write("\nВыберите задание: ");
    }

    private static void RunTask1()
    {
        int a = Checked.ReadInt("\nВведите первое число: ");
        int b = Checked.ReadInt("Введите второе число: ");

        MathOperation add = Calculator.Add;
        MathOperation subtract = Calculator.Subtract;
        MathOperation multiply = Calculator.Multiply;

        Console.WriteLine("\n1.1 Вызов через экземпляры делегата");
        Console.WriteLine($"\nСумма: {add(a, b)}");
        Console.WriteLine($"Разность: {subtract(a, b)}");
        Console.WriteLine($"Произведение: {multiply(a, b)}");

        Console.WriteLine();
        Console.WriteLine("\n1.2 Вызов через Calculate");
        Console.WriteLine($"\nСумма: {Calculator.Calculate
            (a, b, Calculator.Add)}");
        Console.WriteLine($"Разность: {Calculator.Calculate
            (a, b, Calculator.Subtract)}");
        Console.WriteLine($"Произведение: {Calculator.Calculate
            (a, b, Calculator.Multiply)}");
    }

    private static void RunTask2()
    {
        Console.WriteLine("\n2.1 Палиндром");
        string text = Checked.ReadString("\nВведите строку: ");
        Console.WriteLine($"Палиндром: {text.IsPalindrome()}");

        Console.WriteLine();
        Console.WriteLine("2.2 Сумма чётных чисел");
        int count = Checked.NaturalReadInt
            ("\nСколько чисел ввести: ");
        Console.WriteLine();

        List<int> numbers = new();

        for (int i = 0; i < count; i++)
        {
            numbers.Add(Checked.ReadInt($"Число {i + 1}: "));
        }
        Console.WriteLine();
        Console.WriteLine($"Сумма чётных: {numbers.SumEven()}");
    }


    private static void RunTask3()
    {
        Console.WriteLine("\n3.1 Анонимный тип из объекта");
        string title = Checked.ReadString("\nНазвание: ");
        string author = Checked.ReadString("Автор: ");
        int year = Checked.ReadIntInRange
            ("Год издания: ", 1450, 2026);

        Book book = new(title, author, year);
        var shortBook = new
        {
            book.Title,
            book.Author
        };

        Console.WriteLine($"\nНазвание: {shortBook.Title}, " +
            $"автор: {shortBook.Author}");

        Console.WriteLine();
        Console.WriteLine("3.2 Массив анонимных типов");
        Console.WriteLine();
        Random random = new();
        var points = new[]
        {
            new { X = random.Next(-100, 101), 
                Y = random.Next(-100, 101) },
            new { X = random.Next(-100, 101), 
                Y = random.Next(-100, 101) },
            new { X = random.Next(-100, 101),
                Y = random.Next(-100, 101) },
            new { X = random.Next(-100, 101),
                Y = random.Next(-100, 101) },
            new { X = random.Next(-100, 101), 
                Y = random.Next(-100, 101) }
        };

        foreach (var point in points)
        {
            Console.WriteLine($"X = {point.X}, Y = {point.Y}");
        }
    }

    private static void MakeMeow(IEnumerable<IMeowable> meowables)
    {
        foreach (IMeowable item in meowables)
        {
            item.Meow();
        }
    }

    private static void RunTask4()
    {
        Console.WriteLine("\n4.1 Кот мяукает");
        Cat barsik = new("Барсик");
        Console.WriteLine(barsik);
        barsik.Meow();
        barsik.Meow(3);

        Console.WriteLine();
        Console.WriteLine("\n4.2 Интерфейс Мяуканье");
        IMeowable[] meowables =
        {
            new Cat("Мурзик"),
            new Cat("Рыжик"),
            new ToyPanther(),
            new ToyPanther()
        };
        MakeMeow(meowables);

        Console.WriteLine();
        Console.WriteLine("\n4.3 Количество мяуканий");

        Cat trackedCat = new("Снежок");
        MeowCounter counter = new(trackedCat);
        IMeowable[] tracked = { counter };

        int meowTimes = Checked.NaturalReadInt
            ("Сколько раз мяукнет: ");

        for (int i = 0; i < meowTimes; i++)
        {
            MakeMeow(tracked);
        }

        Console.WriteLine($"кот мяукал {counter.Count} раз");
    }



    private static void RunTask5()
    {
        Fraction f1 = ReadFraction(1);
        Fraction f2 = ReadFraction(2);
        Fraction f3 = ReadFraction(3);

        Console.WriteLine();
        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f3} + 5 = {f3 + 5}");
        Console.WriteLine($"5 + {f3} = {5 + f3}");
        Console.WriteLine();

        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f3} - 5 = {f3 - 5}");
        Console.WriteLine($"5 - {f3} = {5 - f3}");
        Console.WriteLine();

        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f3} * 5 = {f3 * 5}");
        Console.WriteLine($"5 * {f3} = {5 * f3}");
        Console.WriteLine();

        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
        Console.WriteLine($"{f3} / 5 = {f3 / 5}");
        Console.WriteLine($"5 / {f3} = {5 / f3}");
        Console.WriteLine();

        Console.WriteLine
            ($"({f1} + {f2}) / {f3} - 5 = {(f1 + f2) / f3 - 5}");



        Console.WriteLine();
        Console.WriteLine("5.2 Сравнение");
        Console.WriteLine
            ($"{f1} {(f1.Equals(f2) ? "=" : "!=")} {f2}");
        Console.WriteLine
            ($"{f1} {(f1.Equals(f3) ? "=" : "!=")} {f3}");



        Console.WriteLine();
        Console.WriteLine("5.3 Клонирование");

        Fraction copy = (Fraction)f1.Clone();

        Console.WriteLine($"Оригинал: {f1}, копия: {copy}");
        Console.WriteLine($"Equals: {f1.Equals(copy)}," +
            $" одна ссылка: {ReferenceEquals(f1, copy)}");



        Console.WriteLine();
        Console.WriteLine("5.4 Кэширование");

        CachedFraction cached = 
            new(new Fraction(f1.Numerator, f1.Denominator));

        Console.WriteLine($"Вещественное значение: " +
            $"{cached.GetDoubleValue()}");

        cached.SetNumerator(Checked.ReadInt
            ("Новый числитель: "));
        cached.SetDenominator(Checked.ReadNotZeroInt
            ("Новый знаменатель: "));

        Console.WriteLine($"После изменения: " +
            $"{cached.GetDoubleValue()}");
    }



    private static Fraction ReadFraction(int number)
    {
        Console.WriteLine();
        Console.WriteLine($"Введите {number} дробь.");

        int numerator, denominator;
        numerator = Checked.ReadInt("Введите числитель: ");
        denominator = Checked.ReadNotZeroInt
            ("Введите знаменатель: ");

        Fraction fraction = new(numerator, denominator);
        Console.WriteLine(fraction);
        return fraction;
    }
}


