

namespace models;



// 1. AccountNumber (string)
// 2. AccountHolder (Customer object)
// 3. Balance (decimal)

public abstract class BankAccount : IDepoists
{
    public string AccountNumber { get; private set; }
    public Customer AccountHolder { get; private set; }

    public decimal Balance
    {
        get;
        private set;
    }
    protected BankAccount(string accNo, Customer cust, decimal balance)
    {
        AccountNumber = accNo;
        AccountHolder = cust;
        Balance = balance;

    }

    public abstract bool WithDraw(decimal amount);


    protected bool CheckWithdraw(decimal amount, decimal maxallowedlimit)
    {
        if (amount <= 0 || amount > maxallowedlimit)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }

    public abstract decimal CalculateInterest();

    public bool Deposit(decimal amount)
    {
        return CheckDeposit(amount);
    }


    protected bool CheckDeposit(decimal amount)
    {
        if (amount <= 0)
        {
            System.Console.WriteLine("Amount is Zero or less than Zero");
            return false;

        }

        Balance += amount;
        return true;
    }

    public abstract bool CanWithdraw(decimal amount);

    public bool CanDeposit(decimal amount)
    {
        return amount > 0;
    }
}