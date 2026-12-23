using MiniBank.Core.Exceptions;

namespace MiniBank.Core.Models;

public class User
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Login { get; private set; }
    public byte[] PasswordHash { get; private set; }
    public byte[] PasswordSalt { get; private set; }
    public BankAccount? Account { get; private set; }
    //public List<Loan> Loans { get; private set; }
    private readonly List<Loan> loans = new();

    public IReadOnlyList<Loan> Loans => loans.AsReadOnly();

    public User(
        string firstName,
        string lastName,
        string login,
        byte[] passwordHash,
        byte[] passwordSalt)
    {
        FirstName = firstName;
        LastName = lastName;
        Login = login;
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        Account = null;
        Loans = new List<Loan>();
    }

    public void SetAccount(BankAccount account)
    {
        if (Account is not null)
        {
            throw new AccountException(
                "У пользователя уже есть банковский счёт.");
        }

        Account = account;
    }
    public void AddLoan(Loan loan)
    {
        ArgumentNullException.ThrowIfNull(loan);

        if (loans.Contains(loan))
        {
            throw new AccountException(
                "Этот кредит уже оформлен.");
        }

        if (loans.Any(existingLoan => !existingLoan.IsRepaid))
        {
            throw new AccountException(
                "У пользователя уже есть непогашенный кредит.");
        }

        loans.Add(loan);
    }
}
