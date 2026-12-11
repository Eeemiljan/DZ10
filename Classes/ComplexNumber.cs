namespace Dz10.ComplexNumbers;

class ComplexNumber
{
    private readonly int real;
    private readonly int imaginary;

    public ComplexNumber(int real, int imaginary)
    {
        this.real = real;
        this.imaginary = imaginary;
    }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(checked(a.real + b.real),
            checked(a.imaginary + b.imaginary));
    }

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(checked(a.real - b.real),
            checked(a.imaginary - b.imaginary));
    }

    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
    {
        long real = (long)a.real * b.real - (long)a.imaginary * b.imaginary;
        long imaginary = checked((long)a.real * b.imaginary + (long)a.imaginary * b.real);
        return new ComplexNumber(checked((int)real), checked((int)imaginary));
    }

    public static bool operator ==(ComplexNumber? a, ComplexNumber? b)
    {
        if (a is null)
        {
            return b is null;
        }

        return b is not null && a.real == b.real && a.imaginary == b.imaginary;
    }

    public static bool operator !=(ComplexNumber? a, ComplexNumber? b)
    {
        return !(a == b);
    }

    public override bool Equals(object? other)
    {
        return this == (other as ComplexNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(real, imaginary);
    }

    public override string ToString()
    {
        if (imaginary < 0)
        {
            return $"{real} - {Math.Abs((long)imaginary)}i";
        }

        return $"{real} + {imaginary}i";
    }
}
