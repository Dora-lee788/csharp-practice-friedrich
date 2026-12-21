using MiniBank.Core.Exceptions;

namespace MiniBank.Core.Models;

public class BankAccount
{
    public string AccountNumber { get; private set; }
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber)
    {
        AccountNumber = accountNumber;
        Balance = 0;
    }

    public void DepositMoney(decimal amount)
    {
        if (amount <= 0)
        {
            throw new AccountException(
                "Сумма пополнения должна быть больше нуля.");
        }

        Balance += amount;
    }

    public void WithdrawMoney(decimal amount)
    {
        if (amount <= 0)
        {
            throw new AccountException(
                "Сумма снятия должна быть больше нуля.");
        }

        if (amount > Balance)
        {
            throw new AccountException(
                "Недостаточно средств на счёте.");
        }

        Balance -= amount;
    }

    public void TransferMoneyTo(BankAccount recipient, decimal amount)
    {
        if (amount <= 0)
        {
            throw new AccountException(
                "Сумма перевода должна быть больше нуля.");
        }

        if (amount > Balance)
        {
            throw new AccountException(
                "Недостаточно средств на счёте.");
        }

        if (recipient == this)
        {
            throw new AccountException(
                "Нельзя перевести деньги самому себе.");
        }

        decimal senderBalance = Balance - amount;
        decimal recipientBalance = recipient.Balance + amount;

        Balance = senderBalance;
        recipient.Balance = recipientBalance;
    }
}

