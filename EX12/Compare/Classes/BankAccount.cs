using System.Collections;

namespace Dz10.AccountComparison;

class BankAccount : IDisposable
{
    private static int lastNumber = 1000;

    private int number;
    private decimal balance = 0m;
    private BankAccountType type = BankAccountType.Current;
    private Queue transactions = new Queue();
    private bool disposed = false;

    private static int GenerateNumber()
    {
        lastNumber++;
        return lastNumber;
    }

    public BankAccount()
    {
        number = GenerateNumber();
    }

    public BankAccount(decimal balance)
    {
        if (balance < 0)
        {
            throw new ArgumentException("Начальный баланс не может быть отрицательным.");
        }

        number = GenerateNumber();
        this.balance = balance;
    }

    public BankAccount(BankAccountType type)
    {
        number = GenerateNumber();
        this.type = type;
    }

    public BankAccount(decimal balance, BankAccountType type)
    {
        if (balance < 0)
        {
            throw new ArgumentException("Начальный баланс не может быть отрицательным.");
        }

        number = GenerateNumber();
        this.balance = balance;
        this.type = type;
    }

    public int GetNumber()
    {
        return number;
    }

    public decimal GetBalance()
    {
        return balance;
    }

    public BankAccountType GetAccountType()
    {
        return type;
    }

    public bool Deposit(decimal amount)
    {
        if (disposed || amount <= 0 || amount > decimal.MaxValue - balance)
        {
            return false;
        }

        balance = balance + amount;
        transactions.Enqueue(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (disposed || amount <= 0 || amount > balance)
        {
            return false;
        }

        balance = balance - amount;
        transactions.Enqueue(new BankTransaction(-amount));
        return true;
    }

    public bool TransferFrom(BankAccount fromAccount, decimal amount)
    {
        if (disposed || fromAccount == this || amount > decimal.MaxValue - balance)
        {
            return false;
        }

        if (!fromAccount.Withdraw(amount))
        {
            return false;
        }

        Deposit(amount);
        return true;
    }

    public void PrintTransactions()
    {
        Console.WriteLine($"Операции по счёту {number}:");

        foreach (BankTransaction transaction in transactions)
        {
            transaction.Print();
        }
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        string[] lines = new string[transactions.Count];
        int i = 0;

        foreach (BankTransaction transaction in transactions)
        {
            lines[i] = transaction.Format();
            i++;
        }

        string fileName = $"transactions-{number}.txt";
        File.WriteAllLines(fileName, lines);

        disposed = true;
        GC.SuppressFinalize(this);
    }

    public static bool operator ==(BankAccount? first, BankAccount? second)
    {
        if (first is null)
        {
            return second is null;
        }

        return second is not null && first.number == second.number
            && first.balance == second.balance && first.type == second.type;
    }

    public static bool operator !=(BankAccount? first, BankAccount? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? other)
    {
        return this == (other as BankAccount);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(number, balance, type);
    }

    public override string ToString()
    {
        return $"Счёт {number}: баланс {balance:F2}, тип {type}";
    }
}
