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
}
