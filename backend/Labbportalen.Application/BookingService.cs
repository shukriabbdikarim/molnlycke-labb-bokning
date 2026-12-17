using System.ComponentModel.DataAnnotations;
using Labbportalen.Domain;

namespace Labbportalen.Application;

public class CreateBookingRequest
{
    [Range(1, int.MaxValue)]
    public int InstrumentId { get; set; }
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }
}

public record BookingDto(
    int Id,
    int UserId,
    int InstrumentId,
    string InstrumentName,
    DateTimeOffset Start,
    DateTimeOffset End,
    string Status,
    bool IsAffected);

public record BookingResult(
    int StatusCode, string Message, BookingDto? Booking = null);

public record SlotDto(DateTimeOffset Start, DateTimeOffset End);

public record AvailabilityResult(
    int StatusCode, List<SlotDto> Slots);

public interface IBookingStore
{
    Task<BookingResult> InTransactionAsync(
        Func<Task<BookingResult>> action);

    Task<Instrument?> FindInstrumentAsync(int id);
    Task<bool> IsAssignedAsync(int userId, int laboratoryId);
    Task<bool> HasTrainingAsync(int userId, int instrumentId);
    Task<List<Availability>> GetScheduleAsync(int instrumentId);

    Task<List<Booking>> GetActiveBetweenAsync(
        int instrumentId, DateTime start, DateTime end);

    Task AddBookingAsync(Booking booking);
}

public class BookingService(IBookingStore store)
{
    public async Task<BookingResult> CreateAsync(
        int userId, string role, CreateBookingRequest request)
    {
        if (role != Roles.Researcher)
            return new(403, "Endast forskare får boka instrument.");

        var now = DateTimeOffset.UtcNow;

        var validation = BookingRules.Validate(
            request.Start, request.End, now);

        if (validation is not null)
            return new(400, validation);

        return await store.InTransactionAsync(async () =>
        {
            var instrument = await store.FindInstrumentAsync(
                request.InstrumentId);

            if (instrument is null)
                return new BookingResult(404, "Instrumentet finns inte.");

            if (instrument.Status != InstrumentStatus.Active)
                return new BookingResult(409, "Instrumentet kan inte bokas.");

            if (!await store.HasTrainingAsync(userId, instrument.Id))
                return new BookingResult(403, "Giltig utbildning saknas.");

            var schedule = await store.GetScheduleAsync(instrument.Id);

            if (!BookingRules.WithinAvailability(
                request.Start, request.End, schedule))
                return new BookingResult(400, "Tiden ligger utanför öppettiderna.");

            var start = request.Start.UtcDateTime;
            var end = request.End.UtcDateTime;

            var existing = await store.GetActiveBetweenAsync(
                instrument.Id, start, end);

            if (existing.Count > 0)
                return new BookingResult(409, "Instrumentet är redan bokat.");

            var booking = new Booking
            {
                UserId = userId,
                InstrumentId = instrument.Id,
                StartUtc = start,
                EndUtc = end,
                CreatedAtUtc = DateTime.UtcNow,
                Status = instrument.RequiresApproval
                    ? BookingStatus.Pending
                    : BookingStatus.Confirmed
            };

            await store.AddBookingAsync(booking);

            return new BookingResult(
                201, "Bokningen skapades.",
                ToDto(booking, instrument.Name));
        });
    }

    public async Task<AvailabilityResult> AvailabilityAsync(
        int id, int userId, string role)
    {
        var instrument = await store.FindInstrumentAsync(id);

        if (instrument is null)
            return new(404, []);

        if (role == Roles.LabManager &&
            !await store.IsAssignedAsync(userId, instrument.LaboratoryId))
            return new(404, []);

        if (instrument.Status == InstrumentStatus.Retired &&
            role == Roles.Researcher)
            return new(404, []);

        if (instrument.Status != InstrumentStatus.Active)
            return new(200, []);

        var now = DateTimeOffset.UtcNow;
        var limit = now.AddDays(14);
        var zone = BookingRules.LabTimeZone;
        var firstDate = TimeZoneInfo.ConvertTime(now, zone).Date;

        var schedule = await store.GetScheduleAsync(id);
        var bookings = await store.GetActiveBetweenAsync(
            id, now.UtcDateTime, limit.UtcDateTime);

        var slots = new List<SlotDto>();

        for (var day = 0; day <= 14; day++)
        {
            var date = firstDate.AddDays(day);

            foreach (var interval in schedule.Where(
                a => a.Day == date.DayOfWeek))
            {
                for (var hour = interval.StartHour;
                     hour < interval.EndHour; hour++)
                {
                    var local = date.AddHours(hour);

                    var start = new DateTimeOffset(
                        local, zone.GetUtcOffset(local));

                    var end = start.AddHours(1);

                    if (start < now || end > limit)
                        continue;

                    if (bookings.Any(b => BookingRules.Overlaps(
                        start.UtcDateTime, end.UtcDateTime,
                        b.StartUtc, b.EndUtc)))
                        continue;

                    slots.Add(new SlotDto(start, end));
                }
            }
        }

        return new(200, slots.OrderBy(s => s.Start).ToList());
    }

    public static BookingDto ToDto(Booking booking, string name) =>
        new(
            booking.Id, booking.UserId, booking.InstrumentId, name,
            new DateTimeOffset(DateTime.SpecifyKind(
                booking.StartUtc, DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(
                booking.EndUtc, DateTimeKind.Utc)),
            booking.Status, booking.IsAffected);
}
