namespace Dz10.Fractions;

class Rational
{
    private readonly int numerator;
    private readonly int denominator;

    public Rational(long numerator, long denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Знаменатель не может быть нулём.");
        }

        if (denominator < 0)
        {
            numerator = checked(-numerator);
            denominator = checked(-denominator);
        }

        long divisor = Gcd(Math.Abs(numerator), denominator);
        this.numerator = checked((int)(numerator / divisor));
        this.denominator = checked((int)(denominator / divisor));
    }

    private static long Gcd(long first, long second)
    {
        while (second != 0)
        {
            long remainder = first % second;
            first = second;
            second = remainder;
        }

        return first;
    }

    public static bool operator ==(Rational? left, Rational? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return right is not null && left.numerator == right.numerator
            && left.denominator == right.denominator;
    }

    public static bool operator !=(Rational? left, Rational? right)
    {
        return !(left == right);
    }

    public override bool Equals(object? other)
    {
        return this == (other as Rational);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(numerator, denominator);
    }

    public static bool operator <(Rational left, Rational right)
    {
        return (long)left.numerator * right.denominator
            < (long)right.numerator * left.denominator;
    }

    public static bool operator >(Rational left, Rational right)
    {
        return right < left;
    }

    public static bool operator <=(Rational left, Rational right)
    {
        return !(left > right);
    }

    public static bool operator >=(Rational left, Rational right)
    {
        return !(left < right);
    }

    public static Rational operator +(Rational left, Rational right)
    {
        return new Rational(
            (long)left.numerator * right.denominator + (long)right.numerator * left.denominator,
            (long)left.denominator * right.denominator);
    }

    public static Rational operator -(Rational left, Rational right)
    {
        return new Rational(
            (long)left.numerator * right.denominator - (long)right.numerator * left.denominator,
            (long)left.denominator * right.denominator);
    }

    public static Rational operator ++(Rational value)
    {
        return value + new Rational(1, 1);
    }

    public static Rational operator --(Rational value)
    {
        return value - new Rational(1, 1);
    }

    public static Rational operator *(Rational left, Rational right)
    {
        return new Rational((long)left.numerator * right.numerator,
            (long)left.denominator * right.denominator);
    }

    public static Rational operator /(Rational left, Rational right)
    {
        return new Rational((long)left.numerator * right.denominator,
            (long)left.denominator * right.numerator);
    }

    public static Rational operator %(Rational left, Rational right)
    {
        if (right.numerator == 0)
        {
            throw new DivideByZeroException("Нельзя найти остаток от деления на ноль.");
        }

        long first = (long)left.numerator * right.denominator;
        long second = (long)right.numerator * left.denominator;

        return new Rational(first % second, (long)left.denominator * right.denominator);
    }

    public static implicit operator Rational(int value)
    {
        return new Rational(value, 1);
    }

    public static explicit operator int(Rational value)
    {
        return value.numerator / value.denominator;
    }

    public static explicit operator float(Rational value)
    {
        return (float)value.numerator / value.denominator;
    }

    public static explicit operator Rational(float value)
    {
        const int scale = 1000000;
        long rounded = checked((long)Math.Round((double)value * scale));
        return new Rational(rounded, scale);
    }

    public override string ToString()
    {
        return $"{numerator}/{denominator}";
    }
}
