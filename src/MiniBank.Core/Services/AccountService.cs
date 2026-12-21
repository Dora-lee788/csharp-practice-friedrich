using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;

namespace MiniBank.Core.Services;

public class AccountService
{
    public BankAccount CreateAccount(User user)
    {
        BankAccount account = new BankAccount(
            Guid.NewGuid().ToString());

        user.SetAccount(account);

        return account;
    }

    public void Deposit(User user, decimal amount)
    {
        if (user.Account is null)
        {
            throw new AccountException(
                "У пользователя нет банковского счёта.");
        }

        user.Account.DepositMoney(amount);
    }

    public void Withdraw(User user, decimal amount)
    {
        if (user.Account is null)
        {
            throw new AccountException(
                "У пользователя нет банковского счёта.");
        }

        user.Account.WithdrawMoney(amount);
    }

    public BankAccount GetAccountInfo(User user)
    {
        if (user.Account is null)
        {
            throw new AccountException(
                "У пользователя нет банковского счёта.");
        }

        return user.Account;
    }
}

