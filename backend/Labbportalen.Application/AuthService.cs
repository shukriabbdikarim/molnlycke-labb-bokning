using System.ComponentModel.DataAnnotations;
using Labbportalen.Domain;

namespace Labbportalen.Application;

public class LoginRequest
{
    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}

public record UserInfo(int Id, string Name, string Email, string Role);

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email);
    Task<User?> FindByIdAsync(int id);
}

public interface IPasswordVerifier
{
    bool Verify(User user, string password);
}

public class AuthService(
    IUserRepository users,
    IPasswordVerifier passwords)
{
    public async Task<UserInfo?> LoginAsync(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(
            request.Email.Trim().ToLowerInvariant());

        if (user is null || !user.IsActive ||
            !passwords.Verify(user, request.Password))
            return null;

        return ToInfo(user);
    }

    public async Task<UserInfo?> GetUserAsync(int id)
    {
        var user = await users.FindByIdAsync(id);
        return user is null || !user.IsActive ? null : ToInfo(user);
    }

    private static UserInfo ToInfo(User user) =>
        new(user.Id, user.Name, user.Email, user.Role);
}
