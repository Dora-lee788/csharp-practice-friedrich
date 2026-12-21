using MiniBank.Core.Exceptions;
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

    public void Repay(decimal amount)
    {
        if (amount <= 0)
        {
            throw new AccountException(
                "Сумма платежа должна быть больше нуля.");
        }

        if (amount > RemainingDebt)
        {
            throw new AccountException(
                "Сумма платежа не может превышать остаток долга.");
        }

        RemainingDebt -= amount;

        if (RemainingDebt == 0)
        {
            IsRepaid = true;
        }
    }
}
