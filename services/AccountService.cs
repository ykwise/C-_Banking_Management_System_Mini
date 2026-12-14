using models;
using System.Linq;
using System.Collections.Generic;

public class AccountService
{
    private readonly List<BankAccount> accounts = [];
    public bool Transfer(BankAccount fromAcc, BankAccount toACC, decimal amount)

    {
        if (fromAcc == null || toACC == null)
        {
            return false;
        }
        if (fromAcc == toACC)
        {
            return false;
        }


        if (amount <= 0)
        {
            return false;
        }

        if (!fromAcc.CanWithdraw(amount) || !toACC.CanDeposit(amount))
        {
            return false;
        }


        if (!fromAcc.WithDraw(amount))
        {
            return false;
        }

        if (!toACC.Deposit(amount))
        {
            return false;

        }

        return true;




    }

    public bool CreateAccount(BankAccount account)
    {
        if (account == null)
        {
            return false;
        }

        if (accounts.Any(a => a.AccountNumber == account.AccountNumber))
        {
            return false;
        }

        accounts.Add(account);
        return true;
    }

    public List<BankAccount> GetAllAccounts()
    {
        return accounts.ToList();
    }

    public BankAccount? GetAccountByNumber(string accountNumber)
    {
        return accounts.FirstOrDefault(
            a => a.AccountNumber == accountNumber);
    }


    public bool Deposit(string accountNumber, decimal amount)
    {
        BankAccount? account = GetAccountByNumber(accountNumber);

        if (account == null)
            return false;

        return account.Deposit(amount);
    }


    public bool Withdraw(string accountNumber, decimal amount)
    {
        BankAccount? account = GetAccountByNumber(accountNumber);

        if (account == null)
            return false;

        return account.WithDraw(amount);
    }

    public decimal? GetBalance(string accountNumber)
    {
        BankAccount? account = GetAccountByNumber(accountNumber);

        if (account == null)
            return null;

        return account.Balance;
    }

}