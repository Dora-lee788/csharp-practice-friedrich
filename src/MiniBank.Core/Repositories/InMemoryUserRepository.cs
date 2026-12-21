using MiniBank.Core.Exceptions;
using MiniBank.Core.Interfaces;
using MiniBank.Core.Models;

namespace MiniBank.Core.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> users = new();

    public void Add(User user)
    {
        if (users.ContainsKey(user.Login))
        {
            throw new AuthenticationException(
                "Пользователь с таким логином уже существует.");
        }

        users.Add(user.Login, user);
    }

    public User? GetByLogin(string login)
    {
        users.TryGetValue(login, out User? user);

        return user;
    }
}
