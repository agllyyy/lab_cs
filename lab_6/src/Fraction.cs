/// <summary>
/// Представляет обыкновенную дробь с числителем и знаменателем.
/// </summary>
public class Fraction : IFraction, ICloneable
{
    private int _numerator;
    private int _denominator;

    /// <summary>
    /// Инициализирует новую дробь, проверяя знак знаменателя
    /// и сокращая дробь.
    /// </summary>
    /// <param name="numerator">Числитель дроби.</param>
    /// <param name="denominator">Знаменатель дроби.</param>
    /// <exception cref="ArgumentException"> Выбрасывается, если
    /// знаменатель равен нулю.</exception>
    public Fraction(int numerator, int denominator)
    {
        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        Numerator = numerator;
        Denominator = denominator;
        Reduce();
    }

    /// <summary>
    /// Получает числитель дроби.
    /// </summary>
    public int Numerator
    {
        get => _numerator;
        private set => _numerator = value;
    }

    /// <summary>
    /// Получает знаменатель дроби.
    /// </summary>
    /// <exception cref="ArgumentException"> Срабатывает при 
    /// попытке установить знаменатель равным нулю.</exception>
    public int Denominator
    {
        get => _denominator;
        private set => _denominator = value != 0
            ? value
            : throw new ArgumentException(
                "Знаменатель не может быть равен нулю.");
    }



    #region Арифметические операторы

    /// <summary>
    /// Сложение двух дробей.
    /// </summary>
    /// <param name="a">Первая дробь.</param>
    /// <param name="b">Вторая дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator +(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator + b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);

    /// <summary>
    /// Сложение дроби и целого числа.
    /// </summary>
    /// <param name="a">Дробь.</param>
    /// <param name="num">Целое число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator +(Fraction a, int num) =>
        new(a.Numerator + num * a.Denominator, a.Denominator);

    /// <summary>
    /// Сложение целого числа и дроби.
    /// </summary>
    /// <param name="num">Целое число.</param>
    /// <param name="a">Дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator +(int num, Fraction a) =>
        a + num;




    /// <summary>
    /// Вычитание одной дроби из другой.
    /// </summary>
    /// <param name="a">Уменьшаемая дробь.</param>
    /// <param name="b">Вычитаемая дробь.</param>
    /// <returns>Новая дробь.</returns>

    public static Fraction operator -(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator - b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);

    /// <summary>
    /// Вычитание целого числа из дроби.
    /// </summary>
    /// <param name="a">Дробь.</param>
    /// <param name="num">Целое число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator -(Fraction a, int num) =>
        new(a.Numerator - num * a.Denominator, a.Denominator);


    /// <summary>
    /// Вычитание дроби из целого числа.
    /// </summary>
    /// <param name="num">Целое число.</param>
    /// <param name="a">Вычитаемая дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator -(int num, Fraction a) =>
        new(num * a.Denominator - a.Numerator, a.Denominator);





    /// <summary>
    /// Умножение двух дробей.
    /// </summary>
    /// <param name="a">Первая дробь.</param>
    /// <param name="b">Вторая дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator *(Fraction a, Fraction b) =>
        new(a.Numerator * b.Numerator,
            a.Denominator * b.Denominator);

    /// <summary>
    /// Умножение дроби на целое число.
    /// </summary>
    /// <param name="a">Дробь.</param>
    /// <param name="num">Число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator *(Fraction a, int num) =>
        new(a.Numerator * num, a.Denominator);

    /// <summary>
    /// Умножение целого числа на дробь.
    /// </summary>
    /// <param name="num">Число.</param>
    /// <param name="a">Дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator *(int num, Fraction a) =>
        a * num;




    /// <summary>
    /// Деление дроби на дробь.
    /// </summary>
    /// <param name="a">Дробь.</param>
    /// <param name="b">Дробь.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator /(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator,
            a.Denominator * b.Numerator);

    /// <summary>
    /// Деление дроби на целое число.
    /// </summary>
    /// <param name="a">Дробь.</param>
    /// <param name="num">Число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator /(Fraction a, int num) =>
        new(a.Numerator, a.Denominator * num);

    /// <summary>
    /// Деление числа на дробь.
    /// </summary>
    /// <param name="a">Дробь.</param>
    /// <param name="num">Число.</param>
    /// <returns>Новая дробь.</returns>
    public static Fraction operator /(int num, Fraction a) =>
        new(num * a.Denominator, a.Numerator);

    #endregion



    /// <summary>
    /// Сокращает дробь на НОД числителя и знаменателя.
    /// </summary>
    private void Reduce()
    {
        int a = Math.Abs(_numerator);
        int b = _denominator;
        int temp;

        while (b != 0)
        {
            temp = b;
            b = a % b;
            a = temp;
        }

        if (a > 1)
        {
            _numerator /= a;
            _denominator /= a;
        }
    }


    /// <summary>
    /// Сравнивает текущую дробь с другим объектом по состоянию.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns>True, если числители и знаменатели равны;
    /// иначе false.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is Fraction other)
        {
            return Numerator == other.Numerator &&
                Denominator == other.Denominator;
        }
        return false;
    }



    /// <summary>
    /// Получение вещественного значения.
    /// </summary>
    /// <returns>Десятичное значение дроби.</returns>
    public double GetDoubleValue() => 
        (double)Numerator / Denominator;

    /// <summary>
    /// Установка числителя.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public void SetNumerator(int numerator)
    {
        Numerator = numerator;
        Reduce();
    }

    /// <summary>
    /// Установка знаменателя.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public void SetDenominator(int denominator)
    {
        if (denominator < 0)
        {
            Numerator = -Numerator;
            denominator = -denominator;
        }

        Denominator = denominator;
        Reduce();
    }


    /// <summary>
    /// Создаёт копию дроби.
    /// </summary>
    /// <returns>Новая дробь с теми же значениями.</returns>
    public object Clone() => 
        new Fraction(Numerator, Denominator);



    /// <summary>
    /// Строковое представление дроби.
    /// </summary>
    /// <returns>Строка вида «числитель/знаменатель».</returns>
    public override string ToString() => 
        $"{Numerator}/{Denominator}";
    
}
