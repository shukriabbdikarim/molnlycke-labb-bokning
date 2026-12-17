using System.Data;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class BookingApprovalStore : IBookingApprovalStore
{
    private readonly LabDbContext _db;

    public BookingApprovalStore(LabDbContext db)
    {
        _db = db;
    }

    private IQueryable<ApprovalDetails> Scoped(int managerId)
    {
        return
            from booking in _db.Bookings.AsNoTracking()
            join instrument in _db.Instruments
                on booking.InstrumentId equals instrument.Id
            join researcher in _db.Users
                on booking.UserId equals researcher.Id
            where _db.LabAssignments.Any(a =>
                a.UserId == managerId &&
                a.LaboratoryId == instrument.LaboratoryId)
            select new ApprovalDetails
            {
                Booking = booking,
                Instrument = instrument,
                Researcher = researcher
            };
    }

    public async Task<List<ManagerBookingDto>> ListAsync(
        int managerId, bool pendingOnly)
    {
        var query = Scoped(managerId);

        if (pendingOnly)
            query = query.Where(x =>
                x.Booking.Status == BookingStatus.Pending);

        var rows = await query
            .OrderBy(x => x.Booking.StartUtc)
            .ToListAsync();

        return rows.Select(x => new ManagerBookingDto(
            x.Booking.Id,
            x.Researcher.Name,
            x.Instrument.Name,
            new DateTimeOffset(DateTime.SpecifyKind(
                x.Booking.StartUtc, DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(
                x.Booking.EndUtc, DateTimeKind.Utc)),
            x.Booking.Status,
            x.Booking.IsAffected
        )).ToList();
    }

    public Task<ApprovalDetails?> FindScopedAsync(
        int id, int managerId)
    {
        return Scoped(managerId).SingleOrDefaultAsync(
            x => x.Booking.Id == id);
    }

    public Task<bool> HasTrainingAsync(
        int userId, int instrumentId)
    {
        return _db.Trainings.AnyAsync(t =>
            t.UserId == userId &&
            t.InstrumentId == instrumentId &&
            t.RevokedAtUtc == null);
    }

    public Task<List<Availability>> GetScheduleAsync(
        int instrumentId)
    {
        return _db.Availabilities
            .Where(a => a.InstrumentId == instrumentId)
            .ToListAsync();
    }

    public Task<bool> HasOverlapAsync(Booking booking)
    {
        return _db.Bookings.AnyAsync(b =>
            b.Id != booking.Id &&
            b.InstrumentId == booking.InstrumentId &&
            (b.Status == BookingStatus.Confirmed ||
             b.Status == BookingStatus.Pending) &&
            b.StartUtc < booking.EndUtc &&
            b.EndUtc > booking.StartUtc);
    }

    public async Task<bool> SetStatusAsync(
        int id, string status)
    {
        var count = await _db.Bookings
            .Where(b => b.Id == id &&
                b.Status == BookingStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(b => b.Status, status));

        return count == 1;
    }

    public async Task<BookingResult> InTransactionAsync(
        Func<Task<BookingResult>> action)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var result = await action();
        await transaction.CommitAsync();

        return result;
    }
}

