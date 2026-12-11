namespace Dz10.Fractions;

class Demo
{
    internal static void Run()
    {
        Console.WriteLine("Упражнение 12.2. Операции с дробями. Ввод не требуется.");

        Rational a = new Rational(1, 2);
        Rational b = new Rational(3, 4);
        Rational whole = 2;

        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"a == 2/4: {a == new Rational(2, 4)}");
        Console.WriteLine($"a.Equals(2/4): {a.Equals(new Rational(2, 4))}");
        Console.WriteLine($"a != b: {a != b}");
        Console.WriteLine($"a < b: {a < b}, a > b: {a > b}");
        Console.WriteLine($"a <= b: {a <= b}, a >= b: {a >= b}");
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a / b = {a / b}");
        Console.WriteLine($"b % a = {b % a}");
        Console.WriteLine($"++a = {++a}");
        Console.WriteLine($"--a = {--a}");
        Console.WriteLine($"int -> дробь: 2 -> {whole}");
        Console.WriteLine($"дробь -> int: {a} -> {(int)a}");
        Console.WriteLine($"дробь -> float: {a} -> {(float)a}");
        Console.WriteLine($"float -> дробь: 0.75 -> {(Rational)0.75f}");
    }
}
