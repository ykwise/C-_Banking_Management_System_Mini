namespace models;

public class CurrentAccount : BankAccount
{
    public decimal OverDraftLimit { get; set; }
    public CurrentAccount(string accNo, Customer cust, decimal balance, decimal overDraftLimit) : base(accNo, cust, balance)
    {
        OverDraftLimit = overDraftLimit;

    }

    public override bool WithDraw(decimal amount)
    {
        return base.CheckWithdraw(amount, Balance + OverDraftLimit);
    }

    public override decimal CalculateInterest()
    {
        return 0;
    }

     public override bool CanWithdraw(decimal amount)
    {
        if(amount <=0 || amount > (Balance + OverDraftLimit))
        {
            return false;
        }

        return true;
    }

}