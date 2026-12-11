namespace Dz10.AccountComparison;

class Demo
{
    internal static void Run()
    {
        Console.WriteLine("Упражнение 12.1. Сравнение банковских счетов.");
        Console.WriteLine("Данные заданы в коде. Ввод не требуется.");

        BankAccount first = new BankAccount(1000m, BankAccountType.Current);
        BankAccount same = first;
        BankAccount second = new BankAccount(1000m, BankAccountType.Current);

        Console.WriteLine(first.ToString());
        Console.WriteLine(second.ToString());
        Console.WriteLine($"first == same: {first == same}");
        Console.WriteLine($"first != second: {first != second}");
        Console.WriteLine($"first.Equals(same): {first.Equals(same)}");
        Console.WriteLine($"first.Equals(second): {first.Equals(second)}");
        Console.WriteLine($"Хеш-коды равного счёта совпадают: {first.GetHashCode() == same.GetHashCode()}");
    }
}
