using System.Data;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class BookingStore(LabDbContext db) : IBookingStore
{
    public async Task<BookingResult> InTransactionAsync(
        Func<Task<BookingResult>> action)
    {
        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var result = await action();
        await transaction.CommitAsync();
        return result;
    }

    public Task<Instrument?> FindInstrumentAsync(int id) =>
        db.Instruments.SingleOrDefaultAsync(i => i.Id == id);

    public Task<bool> IsAssignedAsync(int userId, int laboratoryId) =>
        db.LabAssignments.AnyAsync(a =>
            a.UserId == userId &&
            a.LaboratoryId == laboratoryId);

    public Task<bool> HasTrainingAsync(int userId, int instrumentId) =>
        db.Trainings.AnyAsync(t =>
            t.UserId == userId &&
            t.InstrumentId == instrumentId &&
            t.RevokedAtUtc == null);

    public Task<List<Availability>> GetScheduleAsync(int instrumentId) =>
        db.Availabilities
            .Where(a => a.InstrumentId == instrumentId)
            .ToListAsync();

    public Task<List<Booking>> GetActiveBetweenAsync(
        int instrumentId, DateTime start, DateTime end) =>
        db.Bookings.Where(b =>
            b.InstrumentId == instrumentId &&
            (b.Status == BookingStatus.Confirmed ||
             b.Status == BookingStatus.Pending) &&
            b.StartUtc < end && b.EndUtc > start)
            .ToListAsync();

    public async Task AddBookingAsync(Booking booking)
    {
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
    }
}
