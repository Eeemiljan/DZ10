using System.Collections;

namespace Dz10.Banking;

public class BankAccountFactory
{
    private Hashtable accounts = new Hashtable();

    public int CreateAccount()
    {
        return Register(new BankAccount());
    }

    public int CreateAccount(decimal balance)
    {
        return Register(new BankAccount(balance));
    }

    public int CreateAccount(BankAccountType type)
    {
        return Register(new BankAccount(type));
    }

    public int CreateAccount(decimal balance, BankAccountType type)
    {
        return Register(new BankAccount(balance, type));
    }

    private int Register(BankAccount account)
    {
        int number = account.GetNumber();
        accounts.Add(number, account);
        return number;
    }

    public BankAccount? FindAccount(int number)
    {
        return accounts[number] as BankAccount;
    }

    public bool CloseAccount(int number)
    {
        if (!accounts.ContainsKey(number))
        {
            return false;
        }

        accounts.Remove(number);
        return true;
    }
}
