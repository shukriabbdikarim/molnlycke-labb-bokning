using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class StatisticsStore : IStatisticsStore
{
    private readonly LabDbContext _db;

    public StatisticsStore(LabDbContext db)
    {
        _db = db;
    }

    public Task<bool> IsAssignedAsync(
        int managerId, int laboratoryId)
    {
        return _db.LabAssignments.AnyAsync(a =>
            a.UserId == managerId &&
            a.LaboratoryId == laboratoryId);
    }

    public async Task<List<StatisticsSource>> LoadAsync(
        int laboratoryId,
        DateTime weekStartUtc,
        DateTime weekEndUtc)
    {
        var instruments = await _db.Instruments.AsNoTracking()
            .Where(i => i.LaboratoryId == laboratoryId)
            .OrderBy(i => i.Name)
            .ToListAsync();

        var ids = instruments.Select(i => i.Id).ToList();

        var schedules = await _db.Availabilities.AsNoTracking()
            .Where(a => ids.Contains(a.InstrumentId))
            .ToListAsync();

        var bookings = await _db.Bookings.AsNoTracking()
            .Where(b => ids.Contains(b.InstrumentId) &&
                b.Status == BookingStatus.Confirmed &&
                b.StartUtc < weekEndUtc &&
                b.EndUtc > weekStartUtc)
            .ToListAsync();

        var affected = await (
            from notification in _db.Notifications
            join booking in _db.Bookings
                on notification.BookingId equals booking.Id
            where ids.Contains(booking.InstrumentId) &&
                notification.CreatedAtUtc >= weekStartUtc &&
                notification.CreatedAtUtc < weekEndUtc
            select new
            {
                booking.InstrumentId,
                notification.BookingId
            }
        ).Distinct().ToListAsync();

        return instruments.Select(instrument =>
            new StatisticsSource(
                instrument,
                schedules.Where(
                    a => a.InstrumentId == instrument.Id).ToList(),
                bookings.Where(
                    b => b.InstrumentId == instrument.Id).ToList(),
                affected.Count(
                    a => a.InstrumentId == instrument.Id)
            )).ToList();
    }
}
