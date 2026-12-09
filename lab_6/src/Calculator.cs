using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Бинарная операция над двумя числами.
/// </summary>
/// <param name="a">Первое число.</param>
/// <param name="b">Второе число.</param>
/// <returns>Результат операции.</returns>
public delegate int MathOperation(int a, int b);

/// <summary>
/// Калькулятор с операциями через делегат.
/// </summary>
public static class Calculator
{
    /// <summary>
    /// Сложение двух чисел.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Сумма.</returns>
    public static int Add(int a, int b) => a + b;

    /// <summary>
    /// Вычитание второго числа из первого.
    /// </summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность.</returns>
    public static int Subtract(int a, int b) => a - b;

    /// <summary>
    /// Умножение двух чисел.
    /// </summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение.</returns>
    public static int Multiply(int a, int b) => a * b;

    /// <summary>
    /// Выполняет переданную операцию.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <param name="operation">Делегат операции.</param>
    /// <returns>Результат вычисления.</returns>
    public static int Calculate(int a, int b,
        MathOperation operation) => operation(a, b);
}