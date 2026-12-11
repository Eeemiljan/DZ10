namespace Dz10.AccountComparison;

class BankTransaction
{
    private readonly DateTime time;
    private readonly decimal amount;

    public BankTransaction(decimal amount)
    {
        time = DateTime.Now;
        this.amount = amount;
    }

    public string Format()
    {
        return $"{time:dd.MM.yyyy HH:mm:ss} | {amount:+0.00;-0.00}";
    }

    public void Print()
    {
        Console.WriteLine(Format());
    }
}
