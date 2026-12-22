using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.Tests;

public class TransferServiceTests
{
    [Fact]
    [Trait("Story", "US-04")]
    [Trait("TestStory", "TS-07")]
    public void Transfer_Should_Change_Both_Balances()
    {
        // Подготовка
        User[] users = CreateUsersWithAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.Deposit(users[0], 1000);
        accountService.Deposit(users[1], 500);

        // Действие
        transferService.Transfer(users[0], users[1], 200);

        // Проверка
        Assert.Equal(800, users[0].Account!.Balance);
        Assert.Equal(700, users[1].Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-04")]
    [Trait("TestStory", "TS-08")]
    public void Transfer_Should_Reject_Transfer_To_Self()
    {
        // Подготовка
        User[] users = CreateUsersWithAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.Deposit(users[0], 1000);

        // Действие
        Assert.Throws<AccountException>(
            () => transferService.Transfer(users[0], users[0], 200));

        // Проверка
        Assert.Equal(1000, users[0].Account!.Balance);
        Assert.Equal(0, users[1].Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-04")]
    [Trait("TestStory", "TS-25")]
    public void Transfer_Should_Reject_Amount_Greater_Than_Balance()
    {
        // Подготовка
        User[] users = CreateUsersWithAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.Deposit(users[0], 1000);
        accountService.Deposit(users[1], 500);

        // Действие
        Assert.Throws<AccountException>(
            () => transferService.Transfer(users[0], users[1], 1200));

        // Проверка
        Assert.Equal(1000, users[0].Account!.Balance);
        Assert.Equal(500, users[1].Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-04")]
    public void Transfer_Should_Reject_Zero_Amount()
    {
        // Подготовка
        User[] users = CreateUsersWithAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.Deposit(users[0], 1000);
        accountService.Deposit(users[1], 500);

        // Действие
        Assert.Throws<AccountException>(
            () => transferService.Transfer(users[0], users[1], 0));

        // Проверка
        Assert.Equal(1000, users[0].Account!.Balance);
        Assert.Equal(500, users[1].Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-04")]
    public void Transfer_Should_Reject_Negative_Amount()
    {
        // Подготовка
        User[] users = CreateUsersWithAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.Deposit(users[0], 1000);
        accountService.Deposit(users[1], 500);

        // Действие
        Assert.Throws<AccountException>(
            () => transferService.Transfer(users[0], users[1], -100));

        // Проверка
        Assert.Equal(1000, users[0].Account!.Balance);
        Assert.Equal(500, users[1].Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-04")]
    public void Transfer_Should_Reject_Sender_Without_Account()
    {
        // Подготовка
        User[] users = CreateUsersWithoutAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.CreateAccount(users[1]);
        accountService.Deposit(users[1], 500);

        // Действие
        Assert.Throws<AccountException>(
            () => transferService.Transfer(users[0], users[1], 200));

        // Проверка
        Assert.Null(users[0].Account);
        Assert.Equal(500, users[1].Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-04")]
    public void Transfer_Should_Reject_Recipient_Without_Account()
    {
        // Подготовка
        User[] users = CreateUsersWithoutAccounts();
        TransferService transferService = new TransferService();

        AccountService accountService = new AccountService();
        accountService.CreateAccount(users[0]);
        accountService.Deposit(users[0], 1000);

        // Действие
        Assert.Throws<AccountException>(
            () => transferService.Transfer(users[0], users[1], 200));

        // Проверка
        Assert.Equal(1000, users[0].Account!.Balance);
        Assert.Null(users[1].Account);
    }

    // Метод создаёт двух пользователей и банковские счета для обоих.
    private static User[] CreateUsersWithAccounts()
    {
        User[] users = CreateUsersWithoutAccounts();

        AccountService accountService = new AccountService();
        accountService.CreateAccount(users[0]);
        accountService.CreateAccount(users[1]);

        return users;
    }

    // Метод создаёт двух пользователей без банковских счетов.
    private static User[] CreateUsersWithoutAccounts()
    {
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);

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

        return new User[] { firstUser, secondUser };
    }
}

