using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Labbportalen.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class BookingHistoryTests
{
    private static async Task<BookingDto> CreateAsync(
        HttpClient client)
    {
        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);

        var instrument = instruments.Single(
            i => i.Name == "Mikroskop");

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

    [Fact]
    public async Task CancellationPreservesHistoryAndReleasesTime()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var booking = await CreateAsync(client);

        var response = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var history = await client.GetFromJsonAsync<List<BookingDto>>(
            "/api/bookings/my");

        Assert.NotNull(history);

        var saved = history.Single(b => b.Id == booking.Id);

        Assert.Equal(BookingStatus.Cancelled, saved.Status);

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{booking.InstrumentId}/availability");

        Assert.NotNull(slots);
        Assert.Contains(slots, s => s.Start == booking.Start);

        var repeated = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
    }

    [Fact]
    public async Task OtherResearchersBookingsAreNotAccessible()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var booking = await CreateAsync(client);

        var own = await client.GetFromJsonAsync<List<BookingDto>>(
            "/api/bookings/my");

        Assert.NotNull(own);
        Assert.Contains(own, b => b.Id == booking.Id);

        await CatalogTests.LoginAsync(
            client, "forskare2@labb.example");

        var history = await client.GetFromJsonAsync<List<BookingDto>>(
            "/api/bookings/my");

        Assert.NotNull(history);
        Assert.DoesNotContain(history, b => b.Id == booking.Id);

        var read = await client.GetAsync(
            $"/api/bookings/{booking.Id}");

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);

        var cancel = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
    }

    [Fact]
    public async Task StartedBookingCannotBeCancelled()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        int bookingId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<LabDbContext>();

            var user = await db.Users.SingleAsync(
                u => u.Email == "forskare@labb.example");

            var instrument = await db.Instruments.SingleAsync(
                i => i.Name == "Mikroskop");

            var booking = new Booking
            {
                UserId = user.Id,
                InstrumentId = instrument.Id,
                StartUtc = DateTime.UtcNow.AddHours(-2),
                EndUtc = DateTime.UtcNow.AddHours(-1),
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                Status = BookingStatus.Confirmed
            };

            db.Bookings.Add(booking);
            await db.SaveChangesAsync();

            bookingId = booking.Id;
        }

        var response = await client.PatchAsync(
            $"/api/bookings/{bookingId}/cancel", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var bookingAfter =
            await client.GetFromJsonAsync<BookingDto>(
                $"/api/bookings/{bookingId}");

        Assert.NotNull(bookingAfter);
        Assert.Equal(BookingStatus.Confirmed, bookingAfter.Status);
    }
}
