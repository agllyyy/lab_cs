using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Fraction
{ 
    private int _numerator;
    private int _denominator;

    /// <summary>
    /// Создает новый экземпляр дроби, автоматически проверяя знак и сокращая её.
    /// </summary>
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

    public int Numerator
    {
        get => _numerator;
        private set => _numerator = value;
    }

    public int Denominator
    {
        get { return _denominator; }
        private set => _denominator = value != 0
        ? value
        : throw new ArgumentException
            ("Знаменатель не может быть равен нулю.");
    }

    // Сложение
    public static Fraction operator +(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator + 
            b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);

    public static Fraction operator +(Fraction a, int num) =>
        new(a.Numerator + num * a.Denominator, a.Denominator);

    public static Fraction operator +(int num, Fraction a) =>
        a + num;


    // Вычитание
    public static Fraction operator -(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator - 
            b.Numerator * a.Denominator,
            a.Denominator * b.Denominator);

    public static Fraction operator -(Fraction a, int num) =>
        new(a.Numerator - num * a.Denominator, a.Denominator);

    public static Fraction operator -(int num, Fraction a) =>
        new(num * a.Denominator - a.Numerator, a.Denominator);


    // Умножение
    public static Fraction operator *(Fraction a, Fraction b) =>
        new(a.Numerator * b.Numerator,
            a.Denominator * b.Denominator);

    public static Fraction operator *(Fraction a, int num) =>
        new(a.Numerator * num, a.Denominator);

    public static Fraction operator *(int num, Fraction a) =>
        a * num;


    // Деление
    public static Fraction operator /(Fraction a, Fraction b) =>
        new(a.Numerator * b.Denominator,
            a.Denominator * b.Numerator);

    public static Fraction operator /(Fraction a, int num) =>
        new(a.Numerator, a.Denominator * num);

    public static Fraction operator /(int num, Fraction a) =>
        new(num * a.Denominator, a.Numerator);


    /// <summary>
    /// Вспомогательный метод для сокращения дроби.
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

    public override string ToString()
    {
        string rez = $"{Numerator}/{Denominator}";
        return rez;
    }
}
