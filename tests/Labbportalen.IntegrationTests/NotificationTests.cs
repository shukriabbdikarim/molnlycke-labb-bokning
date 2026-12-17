using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class NotificationTests
{
    private static async Task<BookingDto> BookAsync(
        HttpClient client, string name)
    {
        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);
        var instrument = instruments.Single(i => i.Name == name);

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{instrument.Id}/availability");

        Assert.NotNull(slots);
        var slot = slots.First();

        var response = await client.PostAsJsonAsync(
            "/api/bookings", new
            {
                InstrumentId = instrument.Id,
                Start = slot.Start,
                End = slot.End
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var booking =
            await response.Content.ReadFromJsonAsync<BookingDto>();

        Assert.NotNull(booking);
        return booking;
    }

    private static async Task<NotificationDto> CreateAsync(
        HttpClient client)
    {
        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var booking = await BookAsync(client, "Mikroskop");

        var response = await client.PostAsJsonAsync(
            "/api/fault-reports", new
            {
                InstrumentId = booking.InstrumentId,
                Description = "Testfel på instrumentet."
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var notifications =
            await client.GetFromJsonAsync<List<NotificationDto>>(
                "/api/notifications/my");

        Assert.NotNull(notifications);

        return notifications.Single(n => n.BookingId == booking.Id);
    }

    [Fact]
    public async Task NotificationAllowsManualHandlingWithoutRebooking()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var notification = await CreateAsync(client);

        Assert.Null(notification.ReadAtUtc);

        var history =
            await client.GetFromJsonAsync<List<BookingDto>>(
                "/api/bookings/my");

        Assert.NotNull(history);

        var affected = Assert.Single(history);

        Assert.Equal(notification.BookingId, affected.Id);
        Assert.True(affected.IsAffected);
        Assert.Equal(BookingStatus.Confirmed, affected.Status);

        var read = await client.PatchAsync(
            $"/api/notifications/{notification.Id}/read", null);

        Assert.Equal(HttpStatusCode.NoContent, read.StatusCode);

        var updated =
            await client.GetFromJsonAsync<List<NotificationDto>>(
                "/api/notifications/my");

        Assert.NotNull(updated);

        Assert.NotNull(updated.Single(
            n => n.Id == notification.Id).ReadAtUtc);

        var cancel = await client.PatchAsync(
            $"/api/bookings/{affected.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.NoContent, cancel.StatusCode);

        var replacement = await BookAsync(client, "Centrifug");

        Assert.NotEqual(affected.InstrumentId, replacement.InstrumentId);

        var finalHistory =
            await client.GetFromJsonAsync<List<BookingDto>>(
                "/api/bookings/my");

        Assert.NotNull(finalHistory);
        Assert.Equal(2, finalHistory.Count);

        Assert.Equal(BookingStatus.Cancelled,
            finalHistory.Single(b => b.Id == affected.Id).Status);
    }

    [Fact]
    public async Task OtherResearchersCannotAccessNotification()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var notification = await CreateAsync(client);

        await CatalogTests.LoginAsync(
            client, "forskare2@labb.example");

        var notifications =
            await client.GetFromJsonAsync<List<NotificationDto>>(
                "/api/notifications/my");

        Assert.NotNull(notifications);
        Assert.DoesNotContain(notifications,
            n => n.Id == notification.Id);

        var response = await client.PatchAsync(
            $"/api/notifications/{notification.Id}/read", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("labbchef@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotReadResearcherNotifications(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await client.GetAsync("/api/notifications/my");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
