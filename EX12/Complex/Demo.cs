namespace Dz10.ComplexNumbers;

class Demo
{
    internal static void Run()
    {
        Console.WriteLine("Домашнее задание 12.1. Комплексные числа. Ввод не требуется.");

        ComplexNumber a = new ComplexNumber(2, 3);
        ComplexNumber b = new ComplexNumber(1, -2);
        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a == b: {a == b}");
        Console.WriteLine($"a == (2 + 3i): {a == new ComplexNumber(2, 3)}");
    }
}
