namespace MiniBank.Core.Models;

public class Deposit
{
    public decimal Amount { get; private set; }
    public int TermMonths { get; private set; }
    public decimal ExpectedIncome { get; private set; }

    public Deposit(
        decimal amount,
        int termMonths,
        decimal expectedIncome)
    {
        Amount = amount;
        TermMonths = termMonths;
        ExpectedIncome = expectedIncome;
    }
}
