using System.Linq.Expressions;

namespace models;
public class SavingsAccount : BankAccount
{
    public decimal InterestRate {get; set;} 

    public SavingsAccount(string accNo, Customer cust,decimal balance,decimal interestRate) : base(accNo,cust,balance)
    {
        InterestRate = interestRate;
        
    }

    public override bool WithDraw(decimal amount)
    {
        return base.CheckWithdraw(amount,Balance);
    }

    public override decimal CalculateInterest()
    {
        return (Balance * InterestRate) / 100;
    }

    public override bool CanWithdraw(decimal amount)
    {
        if(amount <=0 || amount > Balance)
        {
            return false;
        }

        return true;
    }

    
}