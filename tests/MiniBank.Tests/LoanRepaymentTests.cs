using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.Tests;

public class LoanRepaymentTests
{
    [Fact]
    [Trait("Story", "US-07")]
    [Trait("TestStory", "TS-13")]
    public void RepayLoan_Should_Reduce_Debt_And_Balance()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, loan);
        user.Account!.WithdrawMoney(5000);
        user.Account.DepositMoney(3000);

        // Действие
        loanService.RepayLoan(user, 1000);

        // Проверка
        Assert.Equal(2000, user.Account.Balance);
        Assert.Equal(4500, loan.RemainingDebt);
        Assert.False(loan.IsRepaid);
    }

    [Fact]
    [Trait("Story", "US-07")]
    [Trait("TestStory", "TS-14")]
    public void RepayLoan_Should_Reject_Payment_Greater_Than_Debt()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, loan);

        decimal balanceBefore = user.Account!.Balance;
        decimal debtBefore = loan.RemainingDebt;

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => loanService.RepayLoan(user, 6000));

        // Проверка
        Assert.Equal(
            "Сумма платежа не может превышать остаток долга.",
            exception.Message);
        Assert.Equal(balanceBefore, user.Account.Balance);
        Assert.Equal(debtBefore, loan.RemainingDebt);
        Assert.False(loan.IsRepaid);
    }

    [Fact]
    [Trait("Story", "US-07")]
    public void RepayLoan_Should_Mark_Loan_As_Repaid()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, loan);
        user.Account!.DepositMoney(500);

        // Действие
        loanService.RepayLoan(user, 5500);

        // Проверка
        Assert.Equal(0, user.Account.Balance);
        Assert.Equal(0, loan.RemainingDebt);
        Assert.True(loan.IsRepaid);
    }

    [Fact]
    [Trait("Story", "US-07")]
    public void RepayLoan_Should_Allow_New_Loan_After_Full_Repayment()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan firstLoan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, firstLoan);
        user.Account!.DepositMoney(500);
        loanService.RepayLoan(user, 5500);

        // Действие
        Loan secondLoan = loanService.CreateLoanOffer(user, 3000, 6);
        loanService.ConfirmLoan(user, secondLoan);

        // Проверка
        Assert.True(firstLoan.IsRepaid);
        Assert.Equal(3000, user.Account.Balance);
        Assert.Equal(2, user.Loans.Count);
        Assert.False(secondLoan.IsRepaid);
    }

    [Fact]
    [Trait("Story", "US-07")]
    public void RepayLoan_Should_Reject_When_User_Has_No_Active_Loan()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => loanService.RepayLoan(user, 1000));

        // Проверка
        Assert.Equal(
            "У пользователя нет непогашенного кредита.",
            exception.Message);
        Assert.Equal(0, user.Account!.Balance);
        Assert.Empty(user.Loans);
    }

    [Fact]
    [Trait("Story", "US-07")]
    public void RepayLoan_Should_Reject_Zero_Payment()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, loan);

        // Действие
        Assert.Throws<AccountException>(
            () => loanService.RepayLoan(user, 0));

        // Проверка
        Assert.Equal(5000, user.Account!.Balance);
        Assert.Equal(5500, loan.RemainingDebt);
    }

    [Fact]
    [Trait("Story", "US-07")]
    public void RepayLoan_Should_Reject_Negative_Payment()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, loan);

        // Действие
        Assert.Throws<AccountException>(
            () => loanService.RepayLoan(user, -1000));

        // Проверка
        Assert.Equal(5000, user.Account!.Balance);
        Assert.Equal(5500, loan.RemainingDebt);
    }

    [Fact]
    [Trait("Story", "US-07")]
    public void RepayLoan_Should_Reject_When_Balance_Is_Insufficient()
    {
        // Подготовка
        User user = CreateUserWithAccount();
        LoanService loanService = new LoanService();

        Loan loan = loanService.CreateLoanOffer(user, 5000, 12);
        loanService.ConfirmLoan(user, loan);
        user.Account!.WithdrawMoney(5000);

        // Действие
        AccountException exception = Assert.Throws<AccountException>(
            () => loanService.RepayLoan(user, 1000));

        // Проверка
        Assert.Equal(
            "Недостаточно средств на счёте.",
            exception.Message);
        Assert.Equal(0, user.Account.Balance);
        Assert.Equal(5500, loan.RemainingDebt);
        Assert.False(loan.IsRepaid);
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

