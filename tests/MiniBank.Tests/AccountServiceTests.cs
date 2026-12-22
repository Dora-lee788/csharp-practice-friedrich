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

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-05")]
    public void Deposit_And_Withdraw_Should_Change_Balance()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);

        accountService.Deposit(user, 1000);

        // Действие
        accountService.Deposit(user, 500);
        accountService.Withdraw(user, 200);

        // Проверка
        Assert.Equal(1300, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-06")]
    public void Withdraw_Should_Reject_Amount_Greater_Than_Balance()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);

        accountService.Deposit(user, 500);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => accountService.Withdraw(user, 700));

        // Проверка
        Assert.Equal("Недостаточно средств на счёте.", exception.Message);
        Assert.Equal(500, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-22")]
    public void Deposit_Should_Reject_Zero_Amount()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => accountService.Deposit(user, 0));

        // Проверка
        Assert.Equal(
            "Сумма пополнения должна быть больше нуля.",
            exception.Message);
        Assert.Equal(0, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-22")]
    public void Withdraw_Should_Reject_Zero_Amount()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);
        accountService.Deposit(user, 500);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => accountService.Withdraw(user, 0));

        // Проверка
        Assert.Equal(
            "Сумма снятия должна быть больше нуля.",
            exception.Message);
        Assert.Equal(500, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-23")]
    public void Deposit_Should_Reject_Negative_Amount()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => accountService.Deposit(user, -100));

        // Проверка
        Assert.Equal(
            "Сумма пополнения должна быть больше нуля.",
            exception.Message);
        Assert.Equal(0, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-23")]
    public void Withdraw_Should_Reject_Negative_Amount()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);
        accountService.Deposit(user, 500);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => accountService.Withdraw(user, -100));

        // Проверка
        Assert.Equal(
            "Сумма снятия должна быть больше нуля.",
            exception.Message);
        Assert.Equal(500, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-03")]
    [Trait("TestStory", "TS-24")]
    public void Withdraw_Should_Allow_Withdraw_Entire_Balance()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);
        accountService.Deposit(user, 500);

        // Действие
        accountService.Withdraw(user, 500);

        // Проверка
        Assert.Equal(0, user.Account!.Balance);
    }

    [Fact]
    [Trait("Story", "US-08")]
    [Trait("TestStory", "TS-15")]
    public void GetAccountInfo_Should_Return_User_Account_Deposits_And_Loans()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);

        accountService.Deposit(user, 10000);

        DepositService depositService = new DepositService();
        depositService.OpenDeposit(user, 5000, 12);

        LoanService loanService = new LoanService();
        Loan loan = loanService.CreateLoanOffer(user, 10000, 12);
        loanService.ConfirmLoan(user, loan);

        // Действие
        BankAccount account = accountService.GetAccountInfo(user);

        // Проверка
        Assert.Equal("Дарья", user.FirstName);
        Assert.Equal("Фридрих", user.LastName);

        Assert.Equal(user.Account, account);
        Assert.False(string.IsNullOrWhiteSpace(account.AccountNumber));
        Assert.Equal(15000, account.Balance);

        Assert.Single(account.Deposits);
        Assert.Equal(5000, account.Deposits[0].Amount);
        Assert.Equal(12, account.Deposits[0].TermMonths);
        Assert.Equal(500, account.Deposits[0].ExpectedIncome);

        Assert.Single(user.Loans);
        Assert.Equal(10000, user.Loans[0].Amount);
        Assert.Equal(12, user.Loans[0].TermMonths);
        Assert.Equal(1000, user.Loans[0].Interest);
        Assert.Equal(11000, user.Loans[0].TotalRepayment);
        Assert.Equal(11000, user.Loans[0].RemainingDebt);
        Assert.False(user.Loans[0].IsRepaid);
    }

    [Fact]
    [Trait("Story", "US-08")]
    [Trait("TestStory", "TS-16")]
    public void GetAccountInfo_Should_Return_Empty_Deposits_And_Loans_When_No_Products()
    {
        // Подготовка
        AccountService accountService = new AccountService();
        User user = CreateUserWithAccount(accountService);

        // Действие
        BankAccount account = accountService.GetAccountInfo(user);

        // Проверка
        Assert.NotNull(account);
        Assert.Empty(account.Deposits);
        Assert.Empty(user.Loans);
    }

    // Метод создаёт пользователя вместе со счётом,
    // поэтому в тестах Account не равен null.
    private static User CreateUserWithAccount(AccountService accountService)
    {
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService authenticationService =
            new AuthenticationService(repository);

        User user = authenticationService.Register(
            "Дарья",
            "Фридрих",
            "daria123",
            "Pass123");

        accountService.CreateAccount(user);

        return user;
    }
}

