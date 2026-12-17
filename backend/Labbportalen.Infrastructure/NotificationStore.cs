using Labbportalen.Application;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class NotificationStore : INotificationStore
{
    private readonly LabDbContext _db;

    public NotificationStore(LabDbContext db)
    {
        _db = db;
    }

    public async Task<List<NotificationDto>> GetOwnAsync(int userId)
    {
        var rows = await (
            from notification in _db.Notifications.AsNoTracking()
            join booking in _db.Bookings
                on notification.BookingId equals booking.Id
            join instrument in _db.Instruments
                on booking.InstrumentId equals instrument.Id
            where notification.UserId == userId &&
                booking.UserId == userId
            orderby notification.CreatedAtUtc descending
            select new
            {
                Notification = notification,
                Booking = booking,
                InstrumentName = instrument.Name
            }
        ).ToListAsync();

        return rows.Select(row => new NotificationDto(
            row.Notification.Id,
            row.Notification.BookingId,
            row.InstrumentName,
            DateTime.SpecifyKind(
                row.Booking.StartUtc, DateTimeKind.Utc),
            DateTime.SpecifyKind(
                row.Booking.EndUtc, DateTimeKind.Utc),
            row.Notification.Message,
            DateTime.SpecifyKind(
                row.Notification.CreatedAtUtc, DateTimeKind.Utc),
            row.Notification.ReadAtUtc.HasValue
                ? DateTime.SpecifyKind(
                    row.Notification.ReadAtUtc.Value,
                    DateTimeKind.Utc)
                : null
        )).ToList();
    }

    public async Task<bool> MarkReadAsync(
        int id, int userId, DateTime nowUtc)
    {
        var query = _db.Notifications.Where(n =>
            n.Id == id && n.UserId == userId &&
            _db.Bookings.Any(b =>
                b.Id == n.BookingId && b.UserId == userId));

        var changed = await query
            .Where(n => n.ReadAtUtc == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(n => n.ReadAtUtc, (DateTime?)nowUtc));

        return changed == 1 || await query.AnyAsync();
    }
}
