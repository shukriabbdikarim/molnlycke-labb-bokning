namespace Labbportalen.Domain;

public static class StatisticsRules
{
    public static double AvailableHours(
        IEnumerable<Availability> schedule)
    {
        return schedule
            .Where(a => a.StartHour >= 0 &&
                a.EndHour <= 24 &&
                a.EndHour > a.StartHour)
            .SelectMany(a => Enumerable.Range(
                a.StartHour, a.EndHour - a.StartHour)
                .Select(hour => (a.Day, hour)))
            .Distinct()
            .Count();
    }

    public static double BookedHours(
        IEnumerable<Booking> bookings,
        DateTime weekStartUtc,
        DateTime weekEndUtc)
    {
        return bookings
            .Where(b => b.Status == BookingStatus.Confirmed &&
                b.StartUtc < weekEndUtc &&
                b.EndUtc > weekStartUtc)
            .Sum(b =>
            {
                var start = b.StartUtc > weekStartUtc
                    ? b.StartUtc : weekStartUtc;

                var end = b.EndUtc < weekEndUtc
                    ? b.EndUtc : weekEndUtc;

                return Math.Max(0, (end - start).TotalHours);
            });
    }

    public static double? Utilization(
        double bookedHours, double availableHours)
    {
        return availableHours <= 0
            ? null
            : Math.Round(bookedHours / availableHours * 100, 2);
    }
}
