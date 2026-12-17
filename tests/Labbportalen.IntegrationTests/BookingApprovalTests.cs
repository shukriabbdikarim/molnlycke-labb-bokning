using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Labbportalen.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class BookingApprovalTests
{
    private static async Task<BookingDto> CreatePendingAsync(
        HttpClient client)
    {
        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);
        var instrument = instruments.Single(
            i => i.Name == "Centrifug");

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
        Assert.Equal(BookingStatus.Pending, booking.Status);
        return booking;
    }

    [Theory]
    [InlineData("approve", BookingStatus.Confirmed)]
    [InlineData("reject", BookingStatus.Rejected)]
    public async Task ManagerCanDecideOwnLabBooking(
        string action, string expectedStatus)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var booking = await CreatePendingAsync(client);

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var pending =
            await client.GetFromJsonAsync<List<ManagerBookingDto>>(
                "/api/bookings/pending");

        Assert.NotNull(pending);
        Assert.Contains(pending, b => b.Id == booking.Id);

        var response = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/{action}", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var repeated = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/{action}", null);

        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var updated = await client.GetFromJsonAsync<BookingDto>(
            $"/api/bookings/{booking.Id}");

        Assert.NotNull(updated);
        Assert.Equal(expectedStatus, updated.Status);

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{booking.InstrumentId}/availability");

        Assert.NotNull(slots);

        if (action == "reject")
            Assert.Contains(slots, s => s.Start == booking.Start);
        else
            Assert.DoesNotContain(slots, s => s.Start == booking.Start);
    }

    [Fact]
    public async Task ManagerCannotDecideForeignLabBooking()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var own = await CreatePendingAsync(client);
        int foreignId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<LabDbContext>();

            var instrument = await db.Instruments.SingleAsync(
                i => i.Name == "Spektrofotometer");

            var booking = new Booking
            {
                UserId = own.UserId,
                InstrumentId = instrument.Id,
                StartUtc = own.Start.UtcDateTime,
                EndUtc = own.End.UtcDateTime,
                CreatedAtUtc = DateTime.UtcNow,
                Status = BookingStatus.Pending
            };

            db.Bookings.Add(booking);
            await db.SaveChangesAsync();

            foreignId = booking.Id;
        }

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var list =
            await client.GetFromJsonAsync<List<ManagerBookingDto>>(
                "/api/bookings/pending");

        Assert.NotNull(list);
        Assert.Contains(list, b => b.Id == own.Id);
        Assert.DoesNotContain(list, b => b.Id == foreignId);

        var approve = await client.PatchAsync(
            $"/api/bookings/{foreignId}/approve", null);

        var reject = await client.PatchAsync(
            $"/api/bookings/{foreignId}/reject", null);

        Assert.Equal(HttpStatusCode.NotFound, approve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, reject.StatusCode);
    }

    [Theory]
    [InlineData("instrument")]
    [InlineData("training")]
    public async Task ApprovalRequiresValidConditions(string condition)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var booking = await CreatePendingAsync(client);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<LabDbContext>();

            if (condition == "instrument")
            {
                var instrument = await db.Instruments.FindAsync(
                    booking.InstrumentId);

                Assert.NotNull(instrument);
                instrument.Status = InstrumentStatus.OutOfService;
            }
            else
            {
                var training = await db.Trainings.SingleAsync(t =>
                    t.UserId == booking.UserId &&
                    t.InstrumentId == booking.InstrumentId &&
                    t.RevokedAtUtc == null);

                training.RevokedAtUtc = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
        }

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var response = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/approve", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var unchanged = await client.GetFromJsonAsync<BookingDto>(
            $"/api/bookings/{booking.Id}");

        Assert.NotNull(unchanged);
        Assert.Equal(BookingStatus.Pending, unchanged.Status);
    }

    [Theory]
    [InlineData("forskare@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotApprove(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        var booking = await CreatePendingAsync(client);

        await CatalogTests.LoginAsync(client, email);

        var response = await client.PatchAsync(
            $"/api/bookings/{booking.Id}/approve", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
