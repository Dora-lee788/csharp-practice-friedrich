using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;

namespace MiniBank.Core.Services;

public class DepositService
{
    private const decimal AnnualInterestRate = 0.10m;

    public Deposit OpenDeposit(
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
                "Сумма вклада должна быть больше нуля.");
        }

        if (termMonths <= 0)
        {
            throw new AccountException(
                "Срок вклада должен быть больше нуля.");
        }

        decimal expectedIncome =
            amount * AnnualInterestRate * termMonths / 12;

        Deposit deposit = new Deposit(
            amount,
            termMonths,
            expectedIncome);

        user.Account.OpenDeposit(deposit);

        return deposit;
    }
}

