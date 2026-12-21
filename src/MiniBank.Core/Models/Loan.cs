namespace MiniBank.Core.Models;

public class Loan
{
    private const decimal AnnualInterestRate = 0.10m;

    public decimal Amount { get; private set; }
    public int TermMonths { get; private set; }
    public decimal Interest { get; private set; }
    public decimal TotalRepayment { get; private set; }
    public decimal RemainingDebt { get; private set; }
    public bool IsRepaid { get; private set; }

    public Loan(decimal amount, int termMonths)
    {
        Amount = amount;
        TermMonths = termMonths;

        Interest = amount * AnnualInterestRate * termMonths / 12;
        TotalRepayment = amount + Interest;

        RemainingDebt = TotalRepayment;
        IsRepaid = false;
    }
}
