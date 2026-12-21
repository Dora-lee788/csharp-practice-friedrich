using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.Tests;

public class AccountServiceTests
{
    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-03")]
    public void CreateAccount_Should_Create_Account_With_Zero_Balance()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);
        AccountService accountService = new AccountService();

        User user = authenticationService.Register(
            "Дарья",
            "Фридрих",
            "daria123",
            "Pass123");

        // Действие
        BankAccount account = accountService.CreateAccount(user);

        // Проверка
        Assert.NotNull(user.Account);
        Assert.Equal(account, user.Account);
        Assert.Equal(0, account.Balance);
        Assert.False(string.IsNullOrWhiteSpace(account.AccountNumber));
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-04")]
    public void CreateAccount_Should_Reject_Second_Account()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);
        AccountService accountService = new AccountService();

        User user = authenticationService.Register(
            "Дарья",
            "Фридрих",
            "daria123",
            "Pass123");

        BankAccount firstAccount = accountService.CreateAccount(user);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => accountService.CreateAccount(user));

        // Проверка
        Assert.Equal(
            "У пользователя уже есть банковский счёт.",
            exception.Message);
        Assert.Equal(firstAccount, user.Account);
    }

    [Fact]
    [Trait("Story", "US-02")]
    [Trait("TestStory", "TS-03")]
    public void CreateAccount_Should_Generate_Unique_Numbers_For_Different_Users()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);
        AccountService accountService = new AccountService();

        User firstUser = authenticationService.Register(
            "Дарья",
            "Фридрих",
            "daria123",
            "Pass123");

        User secondUser = authenticationService.Register(
            "Анна",
            "Иванова",
            "anna123",
            "Pass456");

        // Действие
        BankAccount firstAccount = accountService.CreateAccount(firstUser);
        BankAccount secondAccount = accountService.CreateAccount(secondUser);

        // Проверка
        Assert.NotEqual(
            firstAccount.AccountNumber,
            secondAccount.AccountNumber);
    }
}