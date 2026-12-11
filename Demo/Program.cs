using Dz10.Banking;

namespace Dz10.BankDemo;

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 11.2.");
        Console.WriteLine("Фабрика банковских счетов. Ввод не требуется.");

        BankAccountFactory factory = new BankAccountFactory();
        int[] numbers =
        {
            factory.CreateAccount(),
            factory.CreateAccount(1000m),
            factory.CreateAccount(BankAccountType.Savings),
            factory.CreateAccount(2000m, BankAccountType.Savings)
        };

        foreach (int number in numbers)
        {
            BankAccount? account = factory.FindAccount(number);

            if (account != null)
            {
                Console.WriteLine($"Счёт {number}: {account.GetBalance():F2}, {account.GetAccountType()}");
            }
        }

        int first = numbers[0];
        Console.WriteLine($"Счёт {first} закрыт: {factory.CloseAccount(first)}");
        Console.WriteLine($"Счёт удалён из фабрики: {factory.FindAccount(first) == null}");
    }
}
