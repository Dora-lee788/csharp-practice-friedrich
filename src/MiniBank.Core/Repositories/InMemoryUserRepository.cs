using MiniBank.Core.Interfaces;
using MiniBank.Core.Models;

namespace MiniBank.Core.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    public void Add(User user)
    {
        throw new NotImplementedException();
    }

    public User? GetByLogin(string login)
    {
        throw new NotImplementedException();
    }
}
