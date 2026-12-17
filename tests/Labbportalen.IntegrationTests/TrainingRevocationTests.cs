using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Labbportalen.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class TrainingRevocationTests
{
    [Fact]
    public async Task RevokedTrainingBlocksBookingAndPreservesHistory()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var history =
            await client.GetFromJsonAsync<List<TrainingDto>>(
                "/api/trainings/my");

        Assert.NotNull(history);

        var training = history.Single(t =>
            t.InstrumentName == "Mikroskop" &&
            t.RevokedAtUtc == null);

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{training.InstrumentId}/availability");

        Assert.NotNull(slots);
        var slot = slots.First();

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        int managerId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<LabDbContext>();

            managerId = await db.Users
                .Where(u => u.Email == "labbchef@labb.example")
                .Select(u => u.Id)
                .SingleAsync();
        }

        var before = DateTime.UtcNow;

        var response = await client.PatchAsync(
            $"/api/trainings/{training.Id}/revoke", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var repeated = await client.PatchAsync(
            $"/api/trainings/{training.Id}/revoke", null);

        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var updated =
            await client.GetFromJsonAsync<List<TrainingDto>>(
                "/api/trainings/my");

        Assert.NotNull(updated);

        var revoked = updated.Single(t => t.Id == training.Id);

        Assert.Equal(managerId, revoked.RevokedByUserId);
        Assert.NotNull(revoked.RevokedAtUtc);

        Assert.InRange(revoked.RevokedAtUtc.Value,
            before, DateTime.UtcNow);

        var booking = await client.PostAsJsonAsync(
            "/api/bookings", new
            {
                InstrumentId = training.InstrumentId,
                Start = slot.Start,
                End = slot.End
            });

        Assert.Equal(HttpStatusCode.Forbidden, booking.StatusCode);

        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);

        Assert.False(instruments.Single(
            i => i.Id == training.InstrumentId).CanBook);

        Assert.True(instruments.Single(
            i => i.Name == "Centrifug").CanBook);
    }

    [Fact]
    public async Task ManagerCannotRevokeForeignLabTraining()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        int foreignId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<LabDbContext>();

            var researcher = await db.Users.SingleAsync(
                u => u.Email == "forskare@labb.example");

            var manager = await db.Users.SingleAsync(
                u => u.Email == "labbchef@labb.example");

            var instrument = await db.Instruments.SingleAsync(
                i => i.Name == "Spektrofotometer");

            var training = new Training
            {
                UserId = researcher.Id,
                InstrumentId = instrument.Id,
                GrantedByUserId = manager.Id,
                GrantedAtUtc = DateTime.UtcNow
            };

            db.Trainings.Add(training);
            await db.SaveChangesAsync();

            foreignId = training.Id;
        }

        var response = await client.PatchAsync(
            $"/api/trainings/{foreignId}/revoke", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("forskare@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotRevokeTraining(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await client.PatchAsync(
            "/api/trainings/1/revoke", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
