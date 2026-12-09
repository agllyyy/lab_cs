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

    private static void RunTask1() => 
        Console.WriteLine("Задание 1 пока не реализовано.");

    private static void RunTask2() => 
        Console.WriteLine("Задание 2 пока не реализовано.");

    private static void RunTask3() => 
        Console.WriteLine("Задание 3 пока не реализовано.");

    private static void RunTask4() => 
        Console.WriteLine("Задание 4 пока не реализовано.");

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


