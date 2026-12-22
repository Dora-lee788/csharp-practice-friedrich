using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Services;

namespace MiniBank.App;

public class LoanMenu
{
    private readonly LoanService loanService;

    public LoanMenu(LoanService loanService)
    {
        this.loanService = loanService;
    }

    public void Show(User user)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Кредиты ===");
            Console.WriteLine("1. Оформить кредит");
            Console.WriteLine("2. Погасить кредит");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    CreateLoan(user);
                    break;

                case "2":
                    RepayLoan(user);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню. Попробуйте ещё раз.");
                    break;
            }
        }
    }

    private void CreateLoan(User user)
    {
        Console.WriteLine();
        Console.WriteLine("=== Оформление кредита ===");

        decimal amount = ReadAmount("Введите сумму кредита: ");
        int termMonths = ReadTermMonths();

        try
        {
            Loan loan = loanService.CreateLoanOffer(
                user,
                amount,
                termMonths);

            Console.WriteLine();
            Console.WriteLine("Условия кредита:");
            Console.WriteLine($"Сумма кредита: {loan.Amount}");
            Console.WriteLine($"Срок: {loan.TermMonths} мес.");
            Console.WriteLine($"Проценты: {loan.Interest}");
            Console.WriteLine(
                $"Общая сумма возврата: {loan.TotalRepayment}");

            Console.Write("Оформить кредит? (да/нет): ");
            string answer = Console.ReadLine() ?? string.Empty;

            if (answer.Equals(
                "да",
                StringComparison.OrdinalIgnoreCase))
            {
                loanService.ConfirmLoan(user, loan);

                Console.WriteLine("Кредит успешно оформлен.");

                // Счёт создаётся при регистрации пользователя.
                Console.WriteLine(
                    $"Текущий баланс: {user.Account!.Balance}");
            }
            else
            {
                Console.WriteLine("Оформление кредита отменено.");
            }
        }
        catch (AccountException exception)
        {
            Console.WriteLine(exception.Message);
        }
    }

    private void RepayLoan(User user)
    {
        Console.WriteLine();
        Console.WriteLine("=== Погашение кредита ===");

        Loan? loan = user.Loans.Find(
            existingLoan => !existingLoan.IsRepaid);

        if (loan is null)
        {
            Console.WriteLine("У вас нет непогашенного кредита.");
            return;
        }

        Console.WriteLine($"Остаток долга: {loan.RemainingDebt}");

        // Счёт создаётся при регистрации пользователя.
        Console.WriteLine($"Баланс счёта: {user.Account!.Balance}");

        decimal amount = ReadAmount("Введите сумму платежа: ");

        try
        {
            loanService.RepayLoan(user, amount);

            Console.WriteLine("Платёж успешно выполнен.");
            Console.WriteLine($"Остаток долга: {loan.RemainingDebt}");

            // Счёт создаётся при регистрации пользователя.
            Console.WriteLine($"Текущий баланс: {user.Account!.Balance}");

            if (loan.IsRepaid)
            {
                Console.WriteLine("Кредит полностью погашен.");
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
            Console.Write("Введите срок кредита в месяцах: ");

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
