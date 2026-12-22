using System.Linq;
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
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new AuthenticationException("Введите имя.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new AuthenticationException("Введите фамилию.");
        }

        if (string.IsNullOrWhiteSpace(login))
        {
            throw new AuthenticationException("Введите логин.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new AuthenticationException("Введите пароль.");
        }

        if (password.Length < 6)
        {
            throw new AuthenticationException(
                "Пароль должен содержать минимум 6 символов.");
        }

        if (!password.Any(char.IsDigit))
        {
            throw new AuthenticationException(
                "Пароль должен содержать хотя бы одну цифру.");
        }

        if (!IsValidName(firstName))
        {
            throw new AuthenticationException(
                "Имя может содержать только русские или латинские буквы и дефис.");
        }

        if (!IsValidName(lastName))
        {
            throw new AuthenticationException(
                "Фамилия может содержать только русские или латинские буквы и дефис.");
        }

        if (!IsValidLogin(login))
        {
            throw new AuthenticationException(
                "Логин может содержать только латинские буквы, цифры и знак подчёркивания.");
        }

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

    private static bool IsValidName(string name)
    {
        foreach (char character in name)
        {
            bool isLatinLetter =
                character >= 'A' && character <= 'Z' ||
                character >= 'a' && character <= 'z';

            bool isRussianLetter =
                character >= 'А' && character <= 'Я' ||
                character >= 'а' && character <= 'я' ||
                character == 'Ё' ||
                character == 'ё';

            if (!isLatinLetter && !isRussianLetter && character != '-')
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsValidLogin(string login)
    {
        foreach (char character in login)
        {
            bool isLatinLetter =
                character >= 'A' && character <= 'Z' ||
                character >= 'a' && character <= 'z';

            bool isDigit = character >= '0' && character <= '9';

            if (!isLatinLetter && !isDigit && character != '_')
            {
                return false;
            }
        }

        return true;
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

