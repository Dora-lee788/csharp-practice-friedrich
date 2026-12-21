using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;

namespace MiniBank.Core.Services;

public class TransferService
{
    public void Transfer(User sender, User recipient, decimal amount)
    {
        if (sender.Account is null)
        {
            throw new AccountException(
                "У отправителя нет банковского счёта.");
        }

        if (recipient.Account is null)
        {
            throw new AccountException(
                "У получателя нет банковского счёта.");
        }

        if (sender == recipient)
        {
            throw new AccountException(
                "Нельзя перевести деньги самому себе.");
        }

        sender.Account.TransferMoneyTo(recipient.Account, amount);
    }
}