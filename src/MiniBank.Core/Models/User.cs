namespace MiniBank.Core.Models;

public class User
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Login { get; private set; }
    public byte[] PasswordHash { get; private set; }
    public byte[] PasswordSalt { get; private set; }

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
    }
}
