using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.Tests;

public class DepositServiceTests
{
    [Fact]
    [Trait("Story", "US-05")]
    [Trait("TestStory", "TS-09")]
    public void OpenDeposit_Should_Calculate_Income_And_Change_Balance()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        AccountService accountService = new AccountService();
        DepositService depositService = new DepositService();

        accountService.Deposit(user, 10000);

        // Действие
        Deposit deposit = depositService.OpenDeposit(user, 5000, 12);

        // Проверка
        Assert.Equal(500, deposit.ExpectedIncome);
        Assert.Equal(5000, user.Account!.Balance);
        Assert.Single(user.Account.Deposits);
        Assert.Equal(5000, user.Account.Deposits[0].Amount);
        Assert.Equal(12, user.Account.Deposits[0].TermMonths);
    }

    [Fact]
    [Trait("Story", "US-05")]
    [Trait("TestStory", "TS-10")]
    public void OpenDeposit_Should_Reject_Amount_Greater_Than_Balance()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        AccountService accountService = new AccountService();
        DepositService depositService = new DepositService();

        accountService.Deposit(user, 1000);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => depositService.OpenDeposit(user, 5000, 12));

        // Проверка
        Assert.Equal(
            "Недостаточно средств для открытия вклада.",
            exception.Message);
        Assert.Equal(1000, user.Account!.Balance);
        Assert.Empty(user.Account.Deposits);
    }

    [Fact]
    [Trait("Story", "US-05")]
    public void OpenDeposit_Should_Reject_Zero_Amount()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        AccountService accountService = new AccountService();
        DepositService depositService = new DepositService();

        accountService.Deposit(user, 1000);

        // Действие
        Assert.Throws<AccountException>(
            () => depositService.OpenDeposit(user, 0, 12));

        // Проверка
        Assert.Equal(1000, user.Account!.Balance);
        Assert.Empty(user.Account.Deposits);
    }

    [Fact]
    [Trait("Story", "US-05")]
    public void OpenDeposit_Should_Reject_Negative_Amount()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        AccountService accountService = new AccountService();
        DepositService depositService = new DepositService();

        accountService.Deposit(user, 1000);

        // Действие
        Assert.Throws<AccountException>(
            () => depositService.OpenDeposit(user, -100, 12));

        // Проверка
        Assert.Equal(1000, user.Account!.Balance);
        Assert.Empty(user.Account.Deposits);
    }

    [Fact]
    [Trait("Story", "US-05")]
    public void OpenDeposit_Should_Reject_Zero_Term()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        AccountService accountService = new AccountService();
        DepositService depositService = new DepositService();

        accountService.Deposit(user, 1000);

        // Действие
        Assert.Throws<AccountException>(
            () => depositService.OpenDeposit(user, 500, 0));

        // Проверка
        Assert.Equal(1000, user.Account!.Balance);
        Assert.Empty(user.Account.Deposits);
    }

    [Fact]
    [Trait("Story", "US-05")]
    public void OpenDeposit_Should_Reject_Negative_Term()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        AccountService accountService = new AccountService();
        DepositService depositService = new DepositService();

        accountService.Deposit(user, 1000);

        // Действие
        Assert.Throws<AccountException>(
            () => depositService.OpenDeposit(user, 500, -12));

        // Проверка
        Assert.Equal(1000, user.Account!.Balance);
        Assert.Empty(user.Account.Deposits);
    }

    [Fact]
    [Trait("Story", "US-05")]
    public void OpenDeposit_Should_Reject_User_Without_Account()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);

        User user = authenticationService.Register(
            "Иван",
            "Иванов",
            "ivan",
            "password123");

        DepositService depositService = new DepositService();

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => depositService.OpenDeposit(user, 500, 12));

        // Проверка
        Assert.Equal(
            "У пользователя нет банковского счёта.",
            exception.Message);
    }

    // Метод создаёт пользователя вместе со счётом,
    // поэтому в тестах Account не равен null.
    private static User CreateUserWithAccount()
    {
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);

        User user = authenticationService.Register(
            "Иван",
            "Иванов",
            "ivan",
            "password123");

        AccountService accountService = new AccountService();
        accountService.CreateAccount(user);

        return user;
    }
}
