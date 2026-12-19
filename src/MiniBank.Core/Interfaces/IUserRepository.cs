using MiniBank.Core.Models;

namespace MiniBank.Core.Interfaces;

public interface IUserRepository
{
    void Add(User user);
    User? GetByLogin(string login);
}
