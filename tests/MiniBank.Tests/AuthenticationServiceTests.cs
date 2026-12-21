using MiniBank.Core.Exceptions;
using MiniBank.Core.Models;
using MiniBank.Core.Repositories;
using MiniBank.Core.Services;

namespace MiniBank.Tests;

public class AuthenticationServiceTests
{
    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-01")]
    public void Register_Should_Create_User()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService service = new AuthenticationService(repository);

        // Действие
        User user = service.Register(
            "Дарья",
            "Фридрих",
            "daria123",
            "Pass123");

        // Проверка
        Assert.Equal("Дарья", user.FirstName);
        Assert.Equal("Фридрих", user.LastName);
        Assert.Equal("daria123", user.Login);
        Assert.NotEmpty(user.PasswordHash);
        Assert.NotEmpty(user.PasswordSalt);
        Assert.NotNull(repository.GetByLogin("daria123"));
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-02")]
    public void Register_Should_Reject_Duplicate_Login()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService service = new AuthenticationService(repository);

        service.Register("Дарья", "Фридрих", "daria123", "Pass123");

        // Действие
        AuthenticationException exception = Assert.Throws<AuthenticationException>(
            () => service.Register("Анна", "Иванова", "daria123", "Pass456"));

        // Проверка
        Assert.Equal(
            "Пользователь с таким логином уже существует.",
            exception.Message);
    }

    [Fact]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-19")]
    public void Login_Should_Return_User_With_Valid_Credentials()
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService service = new AuthenticationService(repository);

        service.Register("Дарья", "Фридрих", "daria123", "Pass123");

        // Действие
        User user = service.Login("daria123", "Pass123");

        // Проверка
        Assert.NotNull(user);
        Assert.Equal("daria123", user.Login);
    }

    [Theory]
    [InlineData("daria123", "Wrong123")]
    [InlineData("unknown", "Pass123")]
    [Trait("Story", "US-01")]
    [Trait("TestStory", "TS-21")]
    public void Login_Should_Reject_Invalid_Credentials(
        string login,
        string password)
    {
        // Подготовка
        InMemoryUserRepository repository = new InMemoryUserRepository();
        AuthenticationService service = new AuthenticationService(repository);

        service.Register("Дарья", "Фридрих", "daria123", "Pass123");

        // Действие
        AuthenticationException exception = Assert.Throws<AuthenticationException>(
            () => service.Login(login, password));

        // Проверка
        Assert.Equal("Неверный логин или пароль", exception.Message);
    }
}
