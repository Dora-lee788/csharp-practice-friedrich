using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.Tests;

public class LoanServiceTests
{
    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-11")]
    public void ConfirmLoan_Should_Add_Money_And_Save_Loan()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        Loan loan = loanService.CreateLoanOffer(user, 10000, 12);
        loanService.ConfirmLoan(user, loan);

        // Проверка
        Assert.Equal(10000, user.Account!.Balance);
        Assert.Single(user.Loans);
        Assert.Equal(10000, loan.Amount);
        Assert.Equal(12, loan.TermMonths);
        Assert.Equal(1000, loan.Interest);
        Assert.Equal(11000, loan.TotalRepayment);
        Assert.Equal(11000, loan.RemainingDebt);
        Assert.False(loan.IsRepaid);
    }

    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-12")]
    public void DeclinedLoan_Should_Not_Change_User_State()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        Loan loan = loanService.CreateLoanOffer(user, 10000, 12);

        // Проверка
        Assert.Equal(0, user.Account!.Balance);
        Assert.Empty(user.Loans);
        Assert.Equal(10000, loan.Amount);
    }

    [Fact]
    [Trait("Story", "US-06")]
    [Trait("TestStory", "TS-20")]
    public void CreateLoanOffer_Should_Reject_Second_Active_Loan()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan firstLoan = loanService.CreateLoanOffer(user, 10000, 12);
        loanService.ConfirmLoan(user, firstLoan);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => loanService.CreateLoanOffer(user, 5000, 6));

        // Проверка
        Assert.Equal(
            "У пользователя уже есть непогашенный кредит.",
            exception.Message);
        Assert.Equal(10000, user.Account!.Balance);
        Assert.Single(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-06")]
    public void CreateLoanOffer_Should_Reject_Zero_Amount()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        Assert.Throws<AccountException>(
            () => loanService.CreateLoanOffer(user, 0, 12));

        // Проверка
        Assert.Equal(0, user.Account!.Balance);
        Assert.Empty(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-06")]
    public void CreateLoanOffer_Should_Reject_Negative_Amount()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        Assert.Throws<AccountException>(
            () => loanService.CreateLoanOffer(user, -1000, 12));

        // Проверка
        Assert.Equal(0, user.Account!.Balance);
        Assert.Empty(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-06")]
    public void CreateLoanOffer_Should_Reject_Zero_Term()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        Assert.Throws<AccountException>(
            () => loanService.CreateLoanOffer(user, 10000, 0));

        // Проверка
        Assert.Equal(0, user.Account!.Balance);
        Assert.Empty(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-06")]
    public void CreateLoanOffer_Should_Reject_Negative_Term()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        Assert.Throws<AccountException>(
            () => loanService.CreateLoanOffer(user, 10000, -12));

        // Проверка
        Assert.Equal(0, user.Account!.Balance);
        Assert.Empty(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-06")]
    public void CreateLoanOffer_Should_Reject_User_Without_Account()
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

        LoanService loanService = new LoanService();

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => loanService.CreateLoanOffer(user, 10000, 12));

        // Проверка
        Assert.Equal(
            "У пользователя нет банковского счёта.",
            exception.Message);
        Assert.Empty(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-06")]
    public void ConfirmLoan_Should_Reject_Already_Confirmed_Loan()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 10000, 12);
        loanService.ConfirmLoan(user, loan);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => loanService.ConfirmLoan(user, loan));

        // Проверка
        Assert.Equal(
            "У пользователя уже есть непогашенный кредит.",
            exception.Message);
        Assert.Equal(10000, user.Account!.Balance);
        Assert.Single(user.Loans);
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
