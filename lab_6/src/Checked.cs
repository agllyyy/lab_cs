
internal static class Checked
{
    // проверка на bool
    public static bool ReadBool(string promt)
    {
        Console.Write(promt);
        string? input = Console.ReadLine();

        bool x = true;
        while (true)
        {
            if (bool.TryParse(input, out x))
            {
                return x;
            }
            else
            {
                Console.WriteLine
                    ("Ошибка ввода! Повторите ввод:");
                input = Console.ReadLine();
            }
        }
    }

    // проверка на string
    // ? - польз. может ничего не ввести
    public static int ReadInt(string promt)
    {
        Console.Write(promt);
        string? input = Console.ReadLine();

        // если хотите остановить введите какое то слово/число например и тп
        // в лабах лучше не использовать бесконечные циклы
        int x = 0;
        while (true)
        {
            if (int.TryParse(input, out x))
            {
                return x;
            }
            else
            {
                Console.Write
                    ("Ошибка ввода! Повторите ввод:");
                input = Console.ReadLine();
            }
        }
    }

    public static int NaturalReadInt(string promt)
    {
        Console.Write(promt);
        string? input = Console.ReadLine();

        int x = 0;
        while (true)
        {
            if (int.TryParse(input, out x) && x > 0)
            {
                return x;
            }
            else
            {
                Console.WriteLine
                    ("Ошибка ввода! Повторите ввод:");
                input = Console.ReadLine();
            }
        }
    }

    // проверка на double
    public static double ReadDouble(string promt)
    {
        Console.Write(promt);
        string? input = Console.ReadLine();

        double x = 0;
        while (true)
        {
            if (double.TryParse(input, out x))
            {
                return x;
            }
            else
            {
                Console.WriteLine
                    ("Ошибка ввода! Повторите ввод:");
                input = Console.ReadLine();
            }
        }
    }


    public static uint ReadUint(string promt)
    {
        Console.Write(promt);
        while (true)
        {
            string? input = Console.ReadLine();
            if (uint.TryParse(input, out uint result))
            {
                return result;
            }
            else
            {
                Console.Write
                    ("Ошибка! Введите корректное целое " +
                    "положительное число: ");
            }
        }
    }

    public static byte ReadByte(string promt)
    {
        Console.Write(promt);
        while (true)
        {
            string? input = Console.ReadLine();
            if (byte.TryParse(input, out byte result))
            {
                return result;
            }
            else
            {
                Console.Write
                    ("Ошибка! Введите число от 0 до 255: ");
            }
        }
    }


    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }



    /// <summary>
    /// Считывает целое число, отличное от нуля.
    /// </summary>
    /// <param name="prompt">Текст приглашения ко вводу.</param>
    /// <returns>Целое число, не равное нулю.</returns>
    public static int ReadNotZeroInt(string prompt)
    {
        while (true)
        {
            int x = ReadInt(prompt);
            if (x != 0)
            {
                return x;
            }
            Console.WriteLine(
                "Ошибка! Число не может быть равно нулю.");
        }
    }

    /// <summary>
    /// Считывает целое число в заданном диапазоне.
    /// </summary>
    /// <param name="prompt">Приглашение ко вводу.</param>
    /// <param name="min">Нижняя граница.</param>
    /// <param name="max">Верхняя граница.</param>
    /// <returns>Число в диапазоне.</returns>
    public static int ReadIntInRange
        (string prompt, int min, int max)
    {
        int value = 0;

        while (true)
        {
            value = ReadInt(prompt);
            if (value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine(
                $"Введите число от {min} до {max}.");
        }
    }

}
