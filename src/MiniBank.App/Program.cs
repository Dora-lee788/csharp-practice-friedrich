using MiniBank.Core.Models;
using MiniBank.Core.Services;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Мини-банк");
    }

    public static void DisplayAccountInfo(User user)
    {
        AccountService accountService = new AccountService();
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
}
