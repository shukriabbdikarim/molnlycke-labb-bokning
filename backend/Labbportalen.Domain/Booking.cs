namespace Labbportalen.Domain;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int InstrumentId { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string Status { get; set; } = BookingStatus.Confirmed;
    public bool IsAffected { get; set; }
}

public static class BookingStatus
{
    public const string Confirmed = "Confirmed";
    public const string Pending = "Pending";
    public const string Cancelled = "Cancelled";
    public const string Rejected = "Rejected";
}

public class Availability
{
    public int Id { get; set; }
    public int InstrumentId { get; set; }
    public DayOfWeek Day { get; set; }
    public int StartHour { get; set; }
    public int EndHour { get; set; }
}

public static class BookingRules
{
    public static readonly TimeZoneInfo LabTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    public static string? Validate(
        DateTimeOffset start,
        DateTimeOffset end,
        DateTimeOffset now)
    {
        if (start < now || end <= start)
            return "Ogiltig bokningstid.";

        if (end > now.AddDays(14))
            return "Bokningen får ligga högst två veckor framåt.";

        if (end - start > TimeSpan.FromHours(4))
            return "En bokning får vara högst fyra timmar.";

        var localStart = TimeZoneInfo.ConvertTime(start, LabTimeZone);
        var localEnd = TimeZoneInfo.ConvertTime(end, LabTimeZone);

        if (localStart.TimeOfDay.Ticks % TimeSpan.TicksPerHour != 0 ||
            localEnd.TimeOfDay.Ticks % TimeSpan.TicksPerHour != 0)
            return "Bokningar måste anges i hela timmar.";

        return null;
    }

    public static bool WithinAvailability(
        DateTimeOffset start,
        DateTimeOffset end,
        IEnumerable<Availability> availability)
    {
        var localStart = TimeZoneInfo.ConvertTime(start, LabTimeZone);
        var localEnd = TimeZoneInfo.ConvertTime(end, LabTimeZone);

        return localStart.Date == localEnd.Date &&
            availability.Any(a =>
                a.Day == localStart.DayOfWeek &&
                localStart.TimeOfDay.TotalHours >= a.StartHour &&
                localEnd.TimeOfDay.TotalHours <= a.EndHour);
    }

    public static bool Overlaps(
        DateTime start, DateTime end,
        DateTime existingStart, DateTime existingEnd)
    {
        return start < existingEnd && end > existingStart;
    }
}
