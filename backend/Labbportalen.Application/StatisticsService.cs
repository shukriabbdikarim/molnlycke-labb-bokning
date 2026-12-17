using Labbportalen.Domain;

namespace Labbportalen.Application;

public record InstrumentStatisticsDto(
    int InstrumentId,
    string InstrumentName,
    double BookedHours,
    double AvailableHours,
    double? UtilizationPercent,
    int AffectedBookings
);

public record WeeklyStatisticsDto(
    int LaboratoryId,
    DateOnly WeekStart,
    DateOnly WeekEnd,
    List<InstrumentStatisticsDto> Instruments
);

public record StatisticsSource(
    Instrument Instrument,
    List<Availability> Schedule,
    List<Booking> Bookings,
    int AffectedBookings
);

public interface IStatisticsStore
{
    Task<bool> IsAssignedAsync(int managerId, int laboratoryId);

    Task<List<StatisticsSource>> LoadAsync(
        int laboratoryId,
        DateTime weekStartUtc,
        DateTime weekEndUtc);
}

public class StatisticsService
{
    private readonly IStatisticsStore _store;

    public StatisticsService(IStatisticsStore store)
    {
        _store = store;
    }

    public async Task<WeeklyStatisticsDto?> GetAsync(
        int managerId, int laboratoryId, DateOnly date)
    {
        if (!await _store.IsAssignedAsync(managerId, laboratoryId))
            return null;

        var offset = ((int)date.DayOfWeek + 6) % 7;
        var monday = date.AddDays(-offset);
        var nextMonday = monday.AddDays(7);

        var startUtc = TimeZoneInfo.ConvertTimeToUtc(
            monday.ToDateTime(TimeOnly.MinValue),
            BookingRules.LabTimeZone);

        var endUtc = TimeZoneInfo.ConvertTimeToUtc(
            nextMonday.ToDateTime(TimeOnly.MinValue),
            BookingRules.LabTimeZone);

        var rows = await _store.LoadAsync(
            laboratoryId, startUtc, endUtc);

        var result = rows.Select(row =>
        {
            var available = StatisticsRules.AvailableHours(
                row.Schedule);

            var booked = StatisticsRules.BookedHours(
                row.Bookings, startUtc, endUtc);

            return new InstrumentStatisticsDto(
                row.Instrument.Id,
                row.Instrument.Name,
                booked,
                available,
                StatisticsRules.Utilization(booked, available),
                row.AffectedBookings);
        }).ToList();

        return new WeeklyStatisticsDto(
            laboratoryId, monday, monday.AddDays(6), result);
    }
}
