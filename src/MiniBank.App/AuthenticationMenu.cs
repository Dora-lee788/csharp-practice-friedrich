using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Services;

namespace MiniBank.App;

public class AuthenticationMenu
{
    private readonly AuthenticationService authenticationService;
    private readonly AccountService accountService;

    public AuthenticationMenu(
        AuthenticationService authenticationService,
        AccountService accountService)
    {
        this.authenticationService = authenticationService;
        this.accountService = accountService;
    }

    public User? Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Мини-банк ===");
            Console.WriteLine("1. Регистрация");
            Console.WriteLine("2. Вход");
            Console.WriteLine("0. Выход из банка");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    User? registeredUser = Register();

                    if (registeredUser is not null)
                    {
                        return registeredUser;
                    }

                    break;

                case "2":
                    User? loggedInUser = Login();

                    if (loggedInUser is not null)
                    {
                        return loggedInUser;
                    }

                    break;

                case "0":
                    return null;

                default:
                    Console.WriteLine("Неверный пункт меню. Попробуйте ещё раз.");
                    break;
            }
        }
    }

    private User? Register()
    {
        Console.WriteLine();
        Console.WriteLine("=== Регистрация ===");

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine() ?? string.Empty;

        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine() ?? string.Empty;

        Console.Write("Придумайте логин: ");
        string login = Console.ReadLine() ?? string.Empty;

        Console.Write("Придумайте пароль: ");
        string password = Console.ReadLine() ?? string.Empty;

        try
        {
            User user = authenticationService.Register(
                firstName,
                lastName,
                login,
                password);

            accountService.CreateAccount(user);

            Console.WriteLine("Регистрация прошла успешно!");
            Console.WriteLine("Банковский счёт создан.");

            return user;
        }
        catch (AuthenticationException exception)
        {
            Console.WriteLine(exception.Message);
            return null;
        }
    }

    private User? Login()
    {
        Console.WriteLine();
        Console.WriteLine("=== Вход ===");

        Console.Write("Введите логин: ");
        string login = Console.ReadLine() ?? string.Empty;

        Console.Write("Введите пароль: ");
        string password = Console.ReadLine() ?? string.Empty;

        try
        {
            User user = authenticationService.Login(login, password);

            Console.WriteLine($"Добро пожаловать, {user.FirstName}!");

            return user;
        }
        catch (AuthenticationException exception)
        {
            Console.WriteLine(exception.Message);
            return null;
        }
    }
}
