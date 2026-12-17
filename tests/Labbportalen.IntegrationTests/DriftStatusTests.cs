using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class DriftStatusTests
{
    private static async Task<InstrumentDto> InstrumentAsync(
        HttpClient client, string name)
    {
        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);
        return instruments.Single(i => i.Name == name);
    }

    private static Task<HttpResponseMessage> SetStatusAsync(
        HttpClient client, int id, string status)
    {
        return client.PatchAsJsonAsync(
            $"/api/instruments/{id}/status", new { Status = status });
    }

    private static Task<HttpResponseMessage> BookAsync(
        HttpClient client, int id, SlotDto slot)
    {
        return client.PostAsJsonAsync("/api/bookings", new
        {
            InstrumentId = id,
            Start = slot.Start,
            End = slot.End
        });
    }

    [Fact]
    public async Task ManagerCanStopAndRestoreBookings()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{instrument.Id}/availability");

        Assert.NotNull(slots);

        var first = await BookAsync(
            client, instrument.Id, slots.First());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var stop = await SetStatusAsync(
            client, instrument.Id, InstrumentStatus.OutOfService);

        Assert.Equal(HttpStatusCode.NoContent, stop.StatusCode);

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var stopped = await InstrumentAsync(client, "Mikroskop");

        Assert.False(stopped.CanBook);

        var denied = await BookAsync(
            client, instrument.Id, slots.Skip(1).First());

        Assert.Equal(HttpStatusCode.Conflict, denied.StatusCode);

        var notifications =
            await client.GetFromJsonAsync<List<NotificationDto>>(
                "/api/notifications/my");

        Assert.NotNull(notifications);
        Assert.Single(notifications);

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var restore = await SetStatusAsync(
            client, instrument.Id, InstrumentStatus.Active);

        Assert.Equal(HttpStatusCode.NoContent, restore.StatusCode);

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var restored = await InstrumentAsync(client, "Mikroskop");

        Assert.True(restored.CanBook);

        var accepted = await BookAsync(
            client, instrument.Id, slots.Skip(1).First());

        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
    }

    [Fact]
    public async Task ManagerCannotChangeForeignLabStatus()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(
            client, "Spektrofotometer");

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var response = await SetStatusAsync(
            client, instrument.Id, InstrumentStatus.OutOfService);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ResolvingFaultRestoresInstrument()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");

        var report = await client.PostAsJsonAsync(
            "/api/fault-reports", new
            {
                InstrumentId = instrument.Id,
                Description = "Testfel"
            });

        Assert.Equal(HttpStatusCode.Created, report.StatusCode);

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var faults =
            await client.GetFromJsonAsync<List<FaultReportDto>>(
                "/api/fault-reports");

        Assert.NotNull(faults);
        var fault = Assert.Single(faults);

        var resolved = await client.PatchAsync(
            $"/api/fault-reports/{fault.Id}/resolve", null);

        Assert.Equal(HttpStatusCode.NoContent, resolved.StatusCode);

        var updated =
            await client.GetFromJsonAsync<List<FaultReportDto>>(
                "/api/fault-reports");

        Assert.NotNull(updated);

        Assert.NotNull(updated.Single().ResolvedAtUtc);
        Assert.NotNull(updated.Single().ResolvedByUserId);

        var restored = await InstrumentAsync(client, "Mikroskop");

        Assert.Equal(InstrumentStatus.Active, restored.Status);
    }

    [Theory]
    [InlineData("forskare@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotChangeDriftStatus(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await SetStatusAsync(
            client, 1, InstrumentStatus.Active);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
