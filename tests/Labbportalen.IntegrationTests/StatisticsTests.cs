using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Labbportalen.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class StatisticsTests
{
    [Fact]
    public async Task StatisticsUsesCorrectHoursAndHandlesZeroCapacity()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        int labId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<LabDbContext>();

            var microscope = await db.Instruments.SingleAsync(
                i => i.Name == "Mikroskop");

            var scale = await db.Instruments.SingleAsync(
                i => i.Name == "Laboratorievåg");

            var user = await db.Users.SingleAsync(
                u => u.Email == "forskare@labb.example");

            labId = microscope.LaboratoryId;

            await db.Availabilities
                .Where(a => a.InstrumentId == scale.Id)
                .ExecuteDeleteAsync();

            var start = new DateTime(
                2026, 1, 5, 7, 0, 0, DateTimeKind.Utc);

            var booking = new Booking
            {
                UserId = user.Id,
                InstrumentId = microscope.Id,
                StartUtc = start,
                EndUtc = start.AddHours(2),
                CreatedAtUtc = start.AddDays(-1),
                Status = BookingStatus.Confirmed,
                IsAffected = true
            };

            db.Bookings.Add(booking);

            db.Bookings.Add(new Booking
            {
                UserId = user.Id,
                InstrumentId = microscope.Id,
                StartUtc = start.AddHours(3),
                EndUtc = start.AddHours(4),
                CreatedAtUtc = start.AddDays(-1),
                Status = BookingStatus.Pending
            });

            await db.SaveChangesAsync();

            for (var i = 0; i < 2; i++)
            {
                db.Notifications.Add(new Notification
                {
                    UserId = user.Id,
                    BookingId = booking.Id,
                    Message = "Testnotis",
                    CreatedAtUtc = start.AddMinutes(i)
                });
            }

            await db.SaveChangesAsync();
        }

        var statistics =
            await client.GetFromJsonAsync<WeeklyStatisticsDto>(
                $"/api/statistics/utilization?laboratoryId={labId}&weekStart=2026-01-07");

        Assert.NotNull(statistics);

        Assert.Equal(new DateOnly(2026, 1, 5), statistics.WeekStart);
        Assert.Equal(new DateOnly(2026, 1, 11), statistics.WeekEnd);

        var microscopeStats = statistics.Instruments.Single(
            i => i.InstrumentName == "Mikroskop");

        Assert.Equal(2d, microscopeStats.BookedHours);
        Assert.Equal(45d, microscopeStats.AvailableHours);
        Assert.Equal(4.44, microscopeStats.UtilizationPercent);
        Assert.Equal(1, microscopeStats.AffectedBookings);

        var scaleStats = statistics.Instruments.Single(
            i => i.InstrumentName == "Laboratorievåg");

        Assert.Equal(0d, scaleStats.AvailableHours);
        Assert.Null(scaleStats.UtilizationPercent);
    }

    [Fact]
    public async Task ManagerCannotSeeForeignLaboratoryStatistics()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var laboratories =
            await client.GetFromJsonAsync<List<LaboratoryDto>>(
                "/api/laboratories");

        Assert.NotNull(laboratories);
        var foreign = laboratories.Single(l => l.Name == "Kemilabb");

        await CatalogTests.LoginAsync(
            client, "labbchef@labb.example");

        var response = await client.GetAsync(
            $"/api/statistics/utilization?laboratoryId={foreign.Id}&weekStart=2026-01-05");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("forskare@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotReadStatistics(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await client.GetAsync(
            "/api/statistics/utilization?laboratoryId=1&weekStart=2026-01-05");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
