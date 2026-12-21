using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;

namespace MiniBank.Core.Services;

public class LoanService
{
    public Loan CreateLoanOffer(
        User user,
        decimal amount,
        int termMonths)
    {
        if (user.Account is null)
        {
            throw new AccountException(
                "У пользователя нет банковского счёта.");
        }

        if (amount <= 0)
        {
            throw new AccountException(
                "Сумма кредита должна быть больше нуля.");
        }

        if (termMonths <= 0)
        {
            throw new AccountException(
                "Срок кредита должен быть больше нуля.");
        }

        if (user.Loans.Any(loan => !loan.IsRepaid))
        {
            throw new AccountException(
                "У пользователя уже есть непогашенный кредит.");
        }

        return new Loan(amount, termMonths);
    }

    public void ConfirmLoan(User user, Loan loan)
    {
        if (user.Account is null)
        {
            throw new AccountException(
                "У пользователя нет банковского счёта.");
        }

        if (user.Loans.Any(existingLoan => !existingLoan.IsRepaid))
        {
            throw new AccountException(
                "У пользователя уже есть непогашенный кредит.");
        }

        if (user.Loans.Contains(loan))
        {
            throw new AccountException(
                "Этот кредит уже оформлен.");
        }

        user.Account.DepositMoney(loan.Amount);
        user.Loans.Add(loan);
    }

    public void RepayLoan(User user, decimal amount)
    {
        if (user.Account is null)
        {
            throw new AccountException(
                "У пользователя нет банковского счёта.");
        }

        Loan? loan = user.Loans.FirstOrDefault(
            existingLoan => !existingLoan.IsRepaid);

        if (loan is null)
        {
            throw new AccountException(
                "У пользователя нет непогашенного кредита.");
        }

        if (amount <= 0)
        {
            throw new AccountException(
                "Сумма платежа должна быть больше нуля.");
        }

        if (amount > loan.RemainingDebt)
        {
            throw new AccountException(
                "Сумма платежа не может превышать остаток долга.");
        }

        if (amount > user.Account.Balance)
        {
            throw new AccountException(
                "Недостаточно средств на счёте.");
        }

        user.Account.WithdrawMoney(amount);
        loan.Repay(amount);
    }
}