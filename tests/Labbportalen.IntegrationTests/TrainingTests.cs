using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class TrainingTests
{
    [Fact]
    public async Task GrantSavesAuditAndAppliesOnlyToOneInstrument()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var users =
            await client.GetFromJsonAsync<List<ResearcherOption>>(
                "/api/trainings/researchers");

        Assert.NotNull(users);

        var researcher = users.Single(
            u => u.Name == "Erik Forskare");

        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);

        var microscope = instruments.Single(
            i => i.Name == "Mikroskop");

        var centrifuge = instruments.Single(
            i => i.Name == "Centrifug");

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

        var response = await client.PostAsJsonAsync(
            "/api/trainings", new
            {
                UserId = researcher.Id,
                InstrumentId = microscope.Id
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var duplicate = await client.PostAsJsonAsync(
            "/api/trainings", new
            {
                UserId = researcher.Id,
                InstrumentId = microscope.Id
            });

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

        await CatalogTests.LoginAsync(
            client, "forskare2@labb.example");

        var history =
            await client.GetFromJsonAsync<List<TrainingDto>>(
                "/api/trainings/my");

        Assert.NotNull(history);

        var training = history.Single(t =>
            t.InstrumentId == microscope.Id);

        Assert.All(history, t =>
            Assert.Equal(researcher.Id, t.UserId));

        Assert.Equal(managerId, training.GrantedByUserId);

        Assert.InRange(training.GrantedAtUtc,
            before, DateTime.UtcNow);

        var ownInstruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(ownInstruments);

        Assert.True(ownInstruments.Single(
            i => i.Id == microscope.Id).CanBook);

        Assert.False(ownInstruments.Single(
            i => i.Id == centrifuge.Id).CanBook);

        foreach (var instrumentId in new[]
            { microscope.Id, centrifuge.Id })
        {
            var slots =
                await client.GetFromJsonAsync<List<SlotDto>>(
                    $"/api/instruments/{instrumentId}/availability");

            Assert.NotNull(slots);
            var slot = slots.First();

            var booking = await client.PostAsJsonAsync(
                "/api/bookings", new
                {
                    InstrumentId = instrumentId,
                    Start = slot.Start,
                    End = slot.End
                });

            Assert.Equal(
                instrumentId == microscope.Id
                    ? HttpStatusCode.Created
                    : HttpStatusCode.Forbidden,
                booking.StatusCode);
        }
    }

    [Fact]
    public async Task ManagerCannotGrantTrainingInForeignLab()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);

        var foreign = instruments.Single(
            i => i.Name == "Spektrofotometer");

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var users =
            await client.GetFromJsonAsync<List<ResearcherOption>>(
                "/api/trainings/researchers");

        Assert.NotNull(users);

        var response = await client.PostAsJsonAsync(
            "/api/trainings", new
            {
                UserId = users.First().Id,
                InstrumentId = foreign.Id
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("forskare@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotGrantTraining(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await client.PostAsJsonAsync(
            "/api/trainings", new
            {
                UserId = 1,
                InstrumentId = 1
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
