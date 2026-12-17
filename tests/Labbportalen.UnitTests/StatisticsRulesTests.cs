using Labbportalen.Domain;
using Xunit;

namespace Labbportalen.UnitTests;

public class StatisticsRulesTests
{
    [Fact]
    public void NormalWeekContains45Hours()
    {
        var schedule = Enumerable.Range(1, 5)
            .Select(day => new Availability
            {
                Day = (DayOfWeek)day,
                StartHour = 8,
                EndHour = 17
            });

        Assert.Equal(45d,
            StatisticsRules.AvailableHours(schedule));
    }

    [Fact]
    public void ZeroCapacityIsNotCalculable()
    {
        Assert.Null(StatisticsRules.Utilization(0, 0));
    }

    [Fact]
    public void PercentageIsCalculatedCorrectly()
    {
        Assert.Equal(4.44,
            StatisticsRules.Utilization(2, 45));
    }

    [Fact]
    public void OnlyConfirmedHoursInsideWeekAreCounted()
    {
        var start = new DateTime(
            2026, 1, 5, 0, 0, 0, DateTimeKind.Utc);

        var end = start.AddDays(7);

        var bookings = new[]
        {
            new Booking
            {
                StartUtc = start.AddHours(-1),
                EndUtc = start.AddHours(2),
                Status = BookingStatus.Confirmed
            },
            new Booking
            {
                StartUtc = start.AddHours(3),
                EndUtc = start.AddHours(4),
                Status = BookingStatus.Pending
            },
            new Booking
            {
                StartUtc = start.AddHours(5),
                EndUtc = start.AddHours(6),
                Status = BookingStatus.Cancelled
            }
        };

        Assert.Equal(2d, StatisticsRules.BookedHours(
            bookings, start, end));
    }
}
