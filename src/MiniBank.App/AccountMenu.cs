using MiniBank.Core.Exceptions;
using MiniBank.Core.Interfaces;
using MiniBank.Core.Models;
using MiniBank.Core.Services;

namespace MiniBank.App;

public class AccountMenu
{
    private readonly AccountService accountService;
    private readonly TransferService transferService;
    private readonly DepositService depositService;
    private readonly IUserRepository userRepository;

    public AccountMenu(
        AccountService accountService,
        TransferService transferService,
        DepositService depositService,
        IUserRepository userRepository)
    {
        this.accountService = accountService;
        this.transferService = transferService;
        this.depositService = depositService;
        this.userRepository = userRepository;
    }

    public void Show(User user)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Операции со счётом ===");
            Console.WriteLine("1. Пополнить счёт");
            Console.WriteLine("2. Снять деньги");
            Console.WriteLine("3. Перевести деньги");
            Console.WriteLine("4. Открыть вклад");
            Console.WriteLine("5. Информация о счёте");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    DepositMoney(user);
                    break;

                case "2":
                    WithdrawMoney(user);
                    break;

                case "3":
                    TransferMoney(user);
                    break;

                case "4":
                    OpenDeposit(user);
                    break;

                case "5":
                    DisplayAccountInfo(user);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню. Попробуйте ещё раз.");
                    break;
            }
        }
    }

    private void DepositMoney(User user)
    {
        Console.WriteLine();
        Console.WriteLine("=== Пополнение счёта ===");

        decimal amount = ReadAmount("Введите сумму пополнения: ");

        try
        {
            accountService.Deposit(user, amount);
            Console.WriteLine("Счёт успешно пополнен.");

            // Счёт создаётся при регистрации пользователя.
            Console.WriteLine($"Текущий баланс: {user.Account!.Balance}");
        }
        catch (AccountException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private void WithdrawMoney(User user)
    {
        Console.WriteLine();
        Console.WriteLine("=== Снятие денег ===");

        decimal amount = ReadAmount("Введите сумму снятия: ");

        try
        {
            accountService.Withdraw(user, amount);
            Console.WriteLine("Деньги успешно сняты.");

            // Счёт создаётся при регистрации пользователя.
            Console.WriteLine($"Текущий баланс: {user.Account!.Balance}");
        }
        catch (AccountException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private void TransferMoney(User user)
    {
        Console.WriteLine();
        Console.WriteLine("=== Перевод денег ===");

        Console.Write("Введите логин получателя: ");
        string recipientLogin = Console.ReadLine() ?? string.Empty;

        User? recipient = userRepository.GetByLogin(recipientLogin);

        if (recipient is null)
        {
            Console.WriteLine("Пользователь с таким логином не найден.");
            return;
        }

        decimal amount = ReadAmount("Введите сумму перевода: ");

        try
        {
            transferService.Transfer(user, recipient, amount);

            Console.WriteLine("Перевод успешно выполнен.");

            // Счёт создаётся при регистрации пользователя.
            Console.WriteLine($"Ваш баланс: {user.Account!.Balance}");
        }
        catch (AccountException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private void OpenDeposit(User user)
    {
        Console.WriteLine();
        Console.WriteLine("=== Открытие вклада ===");

        decimal amount = ReadAmount("Введите сумму вклада: ");
        int termMonths = ReadTermMonths();

        try
        {
            Deposit deposit = depositService.OpenDeposit(
                user,
                amount,
                termMonths);

            Console.WriteLine("Вклад успешно открыт.");
            Console.WriteLine($"Сумма вклада: {deposit.Amount}");
            Console.WriteLine($"Срок: {deposit.TermMonths} мес.");
            Console.WriteLine($"Ожидаемый доход: {deposit.ExpectedIncome}");

            // Счёт создаётся при регистрации пользователя.
            Console.WriteLine($"Текущий баланс: {user.Account!.Balance}");
        }
        catch (AccountException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private void DisplayAccountInfo(User user)
    {
        try
        {
            BankAccount account = accountService.GetAccountInfo(user);

            Console.WriteLine();
            Console.WriteLine("=== Информация о счёте ===");
            Console.WriteLine($"Имя: {user.FirstName}");
            Console.WriteLine($"Фамилия: {user.LastName}");
            Console.WriteLine($"Номер счёта: {account.AccountNumber}");
            Console.WriteLine($"Баланс: {account.Balance}");

            Console.WriteLine();
            Console.WriteLine("=== Вклады ===");

            if (account.Deposits.Count == 0)
            {
                Console.WriteLine("У вас пока нет вкладов.");
            }
            else
            {
                foreach (Deposit deposit in account.Deposits)
                {
                    Console.WriteLine($"Сумма: {deposit.Amount}");
                    Console.WriteLine($"Срок: {deposit.TermMonths} мес.");
                    Console.WriteLine(
                        $"Ожидаемый доход: {deposit.ExpectedIncome}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("=== Кредиты ===");

            if (user.Loans.Count == 0)
            {
                Console.WriteLine("У вас пока нет кредитов.");
            }
            else
            {
                foreach (Loan loan in user.Loans)
                {
                    Console.WriteLine($"Сумма кредита: {loan.Amount}");
                    Console.WriteLine($"Срок: {loan.TermMonths} мес.");
                    Console.WriteLine($"Проценты: {loan.Interest}");
                    Console.WriteLine(
                        $"Общая сумма возврата: {loan.TotalRepayment}");
                    Console.WriteLine($"Остаток долга: {loan.RemainingDebt}");
                    Console.WriteLine(
                        $"Статус: {(loan.IsRepaid ? "Погашен" : "Не погашен")}");
                    Console.WriteLine();
                }
            }
        }
        catch (AccountException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private decimal ReadAmount(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(
                Console.ReadLine(),
                out decimal amount))
            {
                return amount;
            }

            Console.WriteLine("Введите корректную сумму.");
        }
    }

    private int ReadTermMonths()
    {
        while (true)
        {
            Console.Write("Введите срок вклада в месяцах: ");

            if (int.TryParse(
                Console.ReadLine(),
                out int termMonths))
            {
                return termMonths;
            }

            Console.WriteLine("Введите корректное количество месяцев.");
        }
    }
}
