using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Книга.
/// </summary>
public class Book
{
    private readonly string _title;
    private readonly string _author;
    private int _year;

    /// <summary>
    /// Инициализирует книгу.
    /// </summary>
    /// <param name="title">Название.</param>
    /// <param name="author">Автор.</param>
    /// <param name="year">Год издания.</param>
    public Book(string title, string author, int year)
    {
        _title = title;
        _author = author;
        _year = year;
    }

    /// <summary>
    /// Название книги.
    /// </summary>
    public string Title => _title;

    /// <summary>
    /// Автор книги.
    /// </summary>
    public string Author => _author;

    /// <summary>
    /// Год издания.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Год вне диапазона 1–2026.</exception>
    public int Year
    {
        get => _year;
        private set => _year = value >= 1450 && value <= 2026
            ? value
            : throw new ArgumentOutOfRangeException(
                nameof(value), "Год должен быть от 1 до 2026.");
    }

    /// <summary>
    /// Строковое представление книги.
    /// </summary>
    /// <returns>Описание книги.</returns>
    public override string ToString() => 
        $"{Title} — {Author} ({Year})";
}