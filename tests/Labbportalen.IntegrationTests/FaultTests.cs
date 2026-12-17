using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Labbportalen.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class FaultTests
{
    private static async Task<InstrumentDto> InstrumentAsync(
        HttpClient client, string name)
    {
        var items = await client.GetFromJsonAsync<List<InstrumentDto>>(
            "/api/instruments");

        Assert.NotNull(items);
        return items.Single(i => i.Name == name);
    }

    private static Task<HttpResponseMessage> ReportAsync(
        HttpClient client, int instrumentId, string description)
    {
        return client.PostAsJsonAsync("/api/fault-reports", new
        {
            InstrumentId = instrumentId,
            Description = description
        });
    }

    [Fact]
    public async Task FaultBlocksBookingAndMarksAffectedBookings()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{instrument.Id}/availability");

        Assert.NotNull(slots);
        var slot = slots.First();

        var bookingResponse = await client.PostAsJsonAsync(
            "/api/bookings", new
            {
                InstrumentId = instrument.Id,
                Start = slot.Start,
                End = slot.End
            });

        Assert.Equal(HttpStatusCode.Created,
            bookingResponse.StatusCode);

        var booking = await bookingResponse.Content
            .ReadFromJsonAsync<BookingDto>();

        Assert.NotNull(booking);

        var response = await ReportAsync(
            client, instrument.Id, "Belysningen fungerar inte.");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var updated = await InstrumentAsync(client, "Mikroskop");

        Assert.Equal(InstrumentStatus.OutOfService, updated.Status);
        Assert.False(updated.CanBook);

        var another = slots.Skip(1).First();

        var denied = await client.PostAsJsonAsync(
            "/api/bookings", new
            {
                InstrumentId = instrument.Id,
                Start = another.Start,
                End = another.End
            });

        Assert.Equal(HttpStatusCode.Conflict, denied.StatusCode);

        var affected = await client.GetFromJsonAsync<BookingDto>(
            $"/api/bookings/{booking.Id}");

        Assert.NotNull(affected);
        Assert.True(affected.IsAffected);
        Assert.Equal(BookingStatus.Confirmed, affected.Status);

        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<LabDbContext>();

        var report = await db.FaultReports.SingleAsync(
            f => f.InstrumentId == instrument.Id);

        Assert.Equal("Belysningen fungerar inte.", report.Description);
        Assert.Equal(booking.UserId, report.ReportedByUserId);

        var notification = await db.Notifications.SingleAsync(
            n => n.BookingId == booking.Id);

        Assert.Equal(report.Id, notification.FaultReportId);
        Assert.Equal(booking.UserId, notification.UserId);
        Assert.Null(notification.ReadAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyDescriptionIsRejected(string description)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");

        var response = await ReportAsync(
            client, instrument.Id, description);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var updated = await InstrumentAsync(client, "Mikroskop");

        Assert.Equal(InstrumentStatus.Active, updated.Status);
    }

    [Fact]
    public async Task ManagerSeesOnlyOwnLabFaults()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var own = await InstrumentAsync(client, "Mikroskop");
        var foreign = await InstrumentAsync(client, "Spektrofotometer");

        Assert.Equal(HttpStatusCode.Created,
            (await ReportAsync(client, own.Id, "Testfel"))
                .StatusCode);

        Assert.Equal(HttpStatusCode.Created,
            (await ReportAsync(client, foreign.Id, "Testfel"))
                .StatusCode);

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var reports =
            await client.GetFromJsonAsync<List<FaultReportDto>>(
                "/api/fault-reports");

        Assert.NotNull(reports);

        Assert.Contains(reports, r => r.InstrumentId == own.Id);
        Assert.DoesNotContain(reports,
            r => r.InstrumentId == foreign.Id);
    }

    [Theory]
    [InlineData("labbchef@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotCreateFaultReport(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await ReportAsync(client, 1, "Testfel");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
