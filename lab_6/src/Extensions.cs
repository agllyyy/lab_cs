using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Расширяющие методы для строк и коллекций.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// </summary>
    /// <param name="text">Проверяемая строка.</param>
    /// <returns>True, если строка читается одинаково в обе стороны.</returns>
    public static bool IsPalindrome(this string text)
    {
        if (text == null)
        {
            return false;
        }

        int left = 0;
        int right = text.Length - 1;

        while (left < right)
        {
            if (text[left] != text[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    /// <summary>
    /// Считает сумму чётных чисел в списке.
    /// </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов.</returns>
    public static int SumEven(this List<int> numbers)
    {
        if (numbers == null)
        {
            return 0;
        }

        int sum = 0;

        foreach (int item in numbers)
        {
            if (item % 2 == 0)
            {
                sum += item;
            }
        }

        return sum;
    }
}
