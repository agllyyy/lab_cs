using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Определяет методы для получения вещественного значения
/// дроби и изменения её числителя и знаменателя.
/// </summary>
public interface IFraction
{
    /// <summary>Получение вещественного значения. </summary>
    /// <returns>Десятичное значение дроби.</returns>
    double GetDoubleValue();

    /// <summary>Установка числителя.</summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(int numerator);

    /// <summary>Установка знаменателя.</summary>
    /// <param name="denominator">Новый знаменатель.</param>
    void SetDenominator(int denominator);

}
