using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class UserRepository(LabDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email) =>
        db.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email);

    public Task<User?> FindByIdAsync(int id) =>
        db.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == id);
}

public class PasswordService : IPasswordVerifier
{
    private readonly PasswordHasher<User> hasher = new();

    public bool Verify(User user, string password) =>
        hasher.VerifyHashedPassword(
            user, user.PasswordHash, password)
            != PasswordVerificationResult.Failed;
}

public static class SeedData
{
    public static async Task SeedUsersAsync(LabDbContext db)
    {
        var accounts = new[]
        {
            new User { Name = "Anna Forskare",
                Email = "forskare@labb.example",
                Role = Roles.Researcher },

            new User { Name = "Erik Forskare",
                Email = "forskare2@labb.example",
                Role = Roles.Researcher },

            new User { Name = "Nico Labbchef",
                Email = "labbchef@labb.example",
                Role = Roles.LabManager },

            new User { Name = "Sara Admin",
                Email = "admin@labb.example",
                Role = Roles.Admin }
        };

        var hasher = new PasswordHasher<User>();

        foreach (var user in accounts)
        {
            if (await db.Users.AnyAsync(u => u.Email == user.Email))
                continue;

            user.PasswordHash =
                hasher.HashPassword(user, "Demo!Labb2026");
            db.Users.Add(user);
        }

        await db.SaveChangesAsync();
    }
}
