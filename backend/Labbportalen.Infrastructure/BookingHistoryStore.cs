using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class BookingHistoryStore : IBookingHistoryStore
{
    private readonly LabDbContext _db;

    public BookingHistoryStore(LabDbContext db)
    {
        _db = db;
    }

    private static BookingDto Map(
        Booking booking, string instrumentName)
    {
        return new BookingDto(
            booking.Id,
            booking.UserId,
            booking.InstrumentId,
            instrumentName,
            new DateTimeOffset(DateTime.SpecifyKind(
                booking.StartUtc, DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(
                booking.EndUtc, DateTimeKind.Utc)),
            booking.Status,
            booking.IsAffected);
    }

    public async Task<List<BookingDto>> GetOwnAsync(int userId)
    {
        var rows = await (
            from booking in _db.Bookings.AsNoTracking()
            join instrument in _db.Instruments
                on booking.InstrumentId equals instrument.Id
            where booking.UserId == userId
            orderby booking.StartUtc descending
            select new { booking, instrument.Name }
        ).ToListAsync();

        return rows.Select(row =>
            Map(row.booking, row.Name)).ToList();
    }

    public async Task<BookingDto?> GetAccessibleAsync(
        int id, int userId, string role)
    {
        if (role != Roles.Researcher &&
            role != Roles.LabManager)
            return null;

        var row = await (
            from booking in _db.Bookings.AsNoTracking()
            join instrument in _db.Instruments
                on booking.InstrumentId equals instrument.Id
            where booking.Id == id &&
                (
                    (role == Roles.Researcher &&
                        booking.UserId == userId) ||
                    (role == Roles.LabManager &&
                        _db.LabAssignments.Any(a =>
                            a.UserId == userId &&
                            a.LaboratoryId == instrument.LaboratoryId))
                )
            select new { booking, instrument.Name }
        ).SingleOrDefaultAsync();

        return row is null
            ? null
            : Map(row.booking, row.Name);
    }

    public async Task<bool> CancelOwnAsync(
        int id, int userId, DateTime nowUtc)
    {
        var affected = await _db.Bookings
            .Where(b => b.Id == id &&
                b.UserId == userId &&
                b.StartUtc > nowUtc &&
                (b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.Pending))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(b => b.Status, BookingStatus.Cancelled));

        return affected == 1;
    }
}
