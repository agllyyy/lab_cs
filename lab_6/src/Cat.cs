using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Кот, умеющий мяукать.
/// </summary>
public class Cat: IMeowable
{
    private readonly string _name;

    /// <summary>
    /// Инициализирует кота с указанным именем.
    /// </summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        _name = string.IsNullOrWhiteSpace(name)
            ? "Безымянный" : name;
    }

    /// <summary>
    /// Имя кота.
    /// </summary>
    public string Name => _name;

    /// <summary>
    /// Однократное мяуканье.
    /// </summary>
    public void Meow() => Console.WriteLine($"{Name}: мяу!");

    /// <summary>
    /// Многократное мяуканье.
    /// </summary>
    /// <param name="N">Количество мяуканий.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Количество меньше 1.</exception>
    public void Meow(int N)
    {
        if (N < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(N),
                "Количество должно быть больше 0.");
        }

        Console.Write($"{Name}: ");
        for (int i = 0; i < N; i++)
        {
            Console.Write(i == 0 ? "мяу" : "-мяу");
        }

        Console.WriteLine("!");
    }

    /// <summary>
    /// Строковое представление кота.
    /// </summary>
    /// <returns>Строка вида «кот: Имя».</returns>
    public override string ToString() => $"кот: {Name}";
}