using Labbportalen.Application;
using Labbportalen.Domain;
using Xunit;

namespace Labbportalen.UnitTests;

public class AuthTests
{
    private class FakeUsers(User? user) : IUserRepository
    {
        public Task<User?> FindByEmailAsync(string email) =>
            Task.FromResult(user?.Email == email ? user : null);

        public Task<User?> FindByIdAsync(int id) =>
            Task.FromResult(user?.Id == id ? user : null);
    }

    private class FakePasswords : IPasswordVerifier
    {
        public bool Verify(User user, string password) =>
            password == "TestPassword";
    }

    private static User CreateUser(string role) => new()
    {
        Id = 1,
        Name = "Test User",
        Email = "test@labb.example",
        Role = role,
        IsActive = true
    };

    [Theory]
    [InlineData(Roles.Researcher)]
    [InlineData(Roles.LabManager)]
    [InlineData(Roles.Admin)]
    public async Task ValidLoginReturnsCorrectRole(string role)
    {
        var auth = new AuthService(
            new FakeUsers(CreateUser(role)),
            new FakePasswords());

        var result = await auth.LoginAsync(new LoginRequest
        {
            Email = "test@labb.example",
            Password = "TestPassword"
        });

        Assert.NotNull(result);
        Assert.Equal(role, result.Role);
    }

    [Fact]
    public async Task WrongPasswordIsDenied()
    {
        var auth = new AuthService(
            new FakeUsers(CreateUser(Roles.Researcher)),
            new FakePasswords());

        var result = await auth.LoginAsync(new LoginRequest
        {
            Email = "test@labb.example",
            Password = "WrongPassword"
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task UnknownUserIsDenied()
    {
        var auth = new AuthService(
            new FakeUsers(null),
            new FakePasswords());

        var result = await auth.LoginAsync(new LoginRequest
        {
            Email = "unknown@labb.example",
            Password = "TestPassword"
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task InactiveUserIsDenied()
    {
        var user = CreateUser(Roles.Researcher);
        user.IsActive = false;

        var auth = new AuthService(
            new FakeUsers(user), new FakePasswords());

        var result = await auth.LoginAsync(new LoginRequest
        {
            Email = user.Email,
            Password = "TestPassword"
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task EmailIsNormalized()
    {
        var auth = new AuthService(
            new FakeUsers(CreateUser(Roles.Researcher)),
            new FakePasswords());

        var result = await auth.LoginAsync(new LoginRequest
        {
            Email = " TEST@LABB.EXAMPLE ",
            Password = "TestPassword"
        });

        Assert.NotNull(result);
    }
}
