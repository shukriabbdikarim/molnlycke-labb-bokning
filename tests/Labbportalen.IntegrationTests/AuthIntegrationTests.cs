using System.Data.Common;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Labbportalen.Api;
using Labbportalen.Application;
using Labbportalen.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class TestApi : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = Convert.ToBase64String(
                        RandomNumberGenerator.GetBytes(32)),
                    ["Demo:Enabled"] = "true"
                }));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<LabDbContext>>();
            services.RemoveAll<
                IDbContextOptionsConfiguration<LabDbContext>>();

            services.AddSingleton<DbConnection>(_ =>
            {
                var connection =
                    new SqliteConnection("Data Source=:memory:");
                connection.Open();
                return connection;
            });

            services.AddDbContext<LabDbContext>((provider, options) =>
                options.UseSqlite(
                    provider.GetRequiredService<DbConnection>()));
        });
    }
}

public class AuthIntegrationTests
{
    [Theory]
    [InlineData("forskare@labb.example", "Researcher")]
    [InlineData("labbchef@labb.example", "LabManager")]
    [InlineData("admin@labb.example", "Admin")]
    public async Task LoginAndMeReturnCorrectRole(
        string email, string role)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest
            {
                Email = email,
                Password = "Demo!Labb2026"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var login = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        Assert.NotNull(login);
        Assert.Equal(role, login.User.Role);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login.Token);

        var user = await client.GetFromJsonAsync<UserInfo>(
            "/api/auth/me");

        Assert.NotNull(user);
        Assert.Equal(role, user.Role);
    }

    [Fact]
    public async Task WrongPasswordReturns401()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest
            {
                Email = "forskare@labb.example",
                Password = "WrongPassword"
            });

        Assert.Equal(HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task MissingTokenReturns401()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task InvalidTokenReturns401()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "invalid-token");

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task TooManyLoginRequestsReturns429()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        for (var i = 0; i < 5; i++)
        {
            using var response = await client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequest
                {
                    Email = "forskare@labb.example",
                    Password = "WrongPassword"
                });

            Assert.Equal(HttpStatusCode.Unauthorized,
                response.StatusCode);
        }

        var blocked = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest
            {
                Email = "forskare@labb.example",
                Password = "WrongPassword"
            });

        Assert.Equal((HttpStatusCode)429, blocked.StatusCode);
    }
}
