using System.Security.Cryptography;
using MiniBank.Core.Exceptions;
using MiniBank.Core.Interfaces;
using MiniBank.Core.Models;

namespace MiniBank.Core.Services;

public class AuthenticationService
{
    private readonly IUserRepository userRepository;

    public AuthenticationService(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public User Register(
        string firstName,
        string lastName,
        string login,
        string password)
    {
        if (userRepository.GetByLogin(login) is not null)
        {
            throw new AuthenticationException(
                "Пользователь с таким логином уже существует.");
        }

        byte[] passwordSalt = RandomNumberGenerator.GetBytes(16);

        byte[] passwordHash = HashPassword(password, passwordSalt);

        User user = new User(
            firstName,
            lastName,
            login,
            passwordHash,
            passwordSalt);

        userRepository.Add(user);

        return user;
    }

    public User Login(string login, string password)
    {
        User? user = userRepository.GetByLogin(login);

        if (user is null ||
            !VerifyPassword(password, user.PasswordSalt, user.PasswordHash))
        {
            throw new AuthenticationException(
                "Неверный логин или пароль");
        }

        return user;
    }

    private static byte[] HashPassword(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32);
    }

    private static bool VerifyPassword(
        string password,
        byte[] salt,
        byte[] expectedHash)
    {
        byte[] actualHash = HashPassword(password, salt);

        return CryptographicOperations.FixedTimeEquals(
            actualHash,
            expectedHash);
    }
}
