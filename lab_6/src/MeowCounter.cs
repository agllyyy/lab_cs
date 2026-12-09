using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Прокси для подсчёта мяуканий.
/// </summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _meowable;
    private int _count;

    /// <summary>
    /// Создаёт счётчик мяуканий для объекта.
    /// </summary>
    /// <param name="meowable">Мяукающий объект.</param>
    public MeowCounter(IMeowable meowable)
    {
        if (meowable == null)
        {
            throw new ArgumentNullException(nameof(meowable));
        }

        _meowable = meowable;
    }

    /// <summary>
    /// Количество выполненных мяуканий.
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// Вызывает мяуканье и увеличивает счётчик.
    /// </summary>
    public void Meow()
    {
        _meowable.Meow();
        _count++;
    }
}