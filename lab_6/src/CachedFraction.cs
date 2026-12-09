using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Декоратор дроби с кэшированием вещественного значения.
/// </summary>
internal class CachedFraction : IFraction
{
    private readonly IFraction _fraction;
    private double? _cache;


    /// <summary>
    /// Инициализирует дробь с кэшем.
    /// </summary>
    /// <param name="fraction">Исходная дробь.</param>
    public CachedFraction(IFraction fraction)
    {
        if (fraction == null)
        {
            throw new ArgumentNullException(nameof(fraction));
        }
        _fraction = fraction;
    }

    /// <summary>
    /// Получение вещественного значения.
    /// </summary>
    /// <returns>Десятичное значение дроби.</returns>
    public double GetDoubleValue()
    {
        if (_cache == null)
        {
            _cache = _fraction.GetDoubleValue();
        }

        return _cache.Value;
    }

    /// <summary>
    /// Установка числителя и сброс кэша.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public void SetNumerator(int numerator)
    {
        _fraction.SetNumerator(numerator);
        _cache = null;
    }

    /// <summary>
    /// Установка знаменателя и сброс кэша.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public void SetDenominator(int denominator)
    {
        _fraction.SetDenominator(denominator);
        _cache = null;
    }

}
