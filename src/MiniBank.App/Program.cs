using MiniBank.Core.Interfaces;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.App;

internal static class Program
{
    private static void Main()
    {
        IUserRepository userRepository = new InMemoryUserRepository();

        AuthenticationService authenticationService =
            new AuthenticationService(userRepository);

        AccountService accountService = new AccountService();
        TransferService transferService = new TransferService();
        DepositService depositService = new DepositService();
        LoanService loanService = new LoanService();

        AuthenticationMenu authenticationMenu =
            new AuthenticationMenu(authenticationService, accountService);

        AccountMenu accountMenu =
            new AccountMenu(
                accountService,
                transferService,
                depositService,
                userRepository);

        LoanMenu loanMenu = new LoanMenu(loanService);

        while (true)
        {
            User? user = authenticationMenu.Show();

            if (user is null)
            {
                Console.WriteLine("Работа банка завершена.");
                return;
            }

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Меню клиента ===");
                Console.WriteLine("1. Операции со счётом");
                Console.WriteLine("2. Кредиты");
                Console.WriteLine("0. Выйти из аккаунта");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        accountMenu.Show(user);
                        break;

                    case "2":
                        loanMenu.Show(user);
                        break;

                    case "0":
                        Console.WriteLine("Вы вышли из аккаунта.");
                        break;

                    default:
                        Console.WriteLine(
                            "Неверный пункт меню. Попробуйте ещё раз.");
                        break;
                }

                if (choice == "0")
                {
                    break;
                }
            }
        }
    }
}
