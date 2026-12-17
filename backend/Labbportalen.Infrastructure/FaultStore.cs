using System.Data;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class FaultStore : IFaultStore
{
    private readonly LabDbContext _db;

    public FaultStore(LabDbContext db)
    {
        _db = db;
    }

    public Task<Instrument?> FindInstrumentAsync(int id)
    {
        return _db.Instruments.SingleOrDefaultAsync(i => i.Id == id);
    }

    public Task<Instrument?> FindScopedInstrumentAsync(
        int id, int managerId)
    {
        return _db.Instruments.SingleOrDefaultAsync(i =>
            i.Id == id &&
            _db.LabAssignments.Any(a =>
                a.UserId == managerId &&
                a.LaboratoryId == i.LaboratoryId));
    }

    public Task<FaultReport?> FindScopedReportAsync(
        int id, int managerId)
    {
        return _db.FaultReports.SingleOrDefaultAsync(r =>
            r.Id == id &&
            _db.Instruments.Any(i =>
                i.Id == r.InstrumentId &&
                _db.LabAssignments.Any(a =>
                    a.UserId == managerId &&
                    a.LaboratoryId == i.LaboratoryId)));
    }

    private async Task MarkAffectedAsync(
        Instrument instrument, DateTime now, int? reportId)
    {
        var bookings = await _db.Bookings.Where(b =>
            b.InstrumentId == instrument.Id &&
            b.StartUtc > now &&
            (b.Status == BookingStatus.Confirmed ||
             b.Status == BookingStatus.Pending))
            .ToListAsync();

        foreach (var booking in bookings)
        {
            booking.IsAffected = true;

            _db.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                BookingId = booking.Id,
                FaultReportId = reportId,
                Message = $"{instrument.Name} är inte tillgängligt. " +
                    "Din bokning är berörd. Du kan avboka " +
                    "eller välja ett annat instrument.",
                CreatedAtUtc = now
            });
        }
    }

    public async Task<int> ReportAsync(
        FaultReport report, Instrument instrument)
    {
        instrument.Status = InstrumentStatus.OutOfService;

        _db.FaultReports.Add(report);
        await _db.SaveChangesAsync();

        await MarkAffectedAsync(
            instrument, report.ReportedAtUtc, report.Id);

        await _db.SaveChangesAsync();

        return report.Id;
    }

    public async Task ChangeStatusAsync(
        Instrument instrument, string status, int managerId)
    {
        var previousStatus = instrument.Status;
        var now = DateTime.UtcNow;

        instrument.Status = status;

        if ((status == InstrumentStatus.OutOfService || status == InstrumentStatus.Retired) &&
            previousStatus != status)
        {
            await MarkAffectedAsync(instrument, now, null);
        }

        if (status == InstrumentStatus.Active)
        {
            var reports = await _db.FaultReports
                .Where(r => r.InstrumentId == instrument.Id &&
                    r.ResolvedAtUtc == null)
                .ToListAsync();

            foreach (var report in reports)
            {
                report.ResolvedAtUtc = now;
                report.ResolvedByUserId = managerId;
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task<List<FaultReportDto>> ListAsync(int managerId)
    {
        var rows = await (
            from report in _db.FaultReports.AsNoTracking()
            join instrument in _db.Instruments
                on report.InstrumentId equals instrument.Id
            join user in _db.Users
                on report.ReportedByUserId equals user.Id
            where _db.LabAssignments.Any(a =>
                a.UserId == managerId &&
                a.LaboratoryId == instrument.LaboratoryId)
            orderby report.ReportedAtUtc descending
            select new
            {
                Report = report,
                InstrumentName = instrument.Name,
                ResearcherName = user.Name
            }
        ).ToListAsync();

        return rows.Select(row => new FaultReportDto(
            row.Report.Id,
            row.Report.InstrumentId,
            row.InstrumentName,
            row.ResearcherName,
            row.Report.Description,
            DateTime.SpecifyKind(
                row.Report.ReportedAtUtc, DateTimeKind.Utc),
            row.Report.ResolvedAtUtc.HasValue
                ? DateTime.SpecifyKind(
                    row.Report.ResolvedAtUtc.Value,
                    DateTimeKind.Utc)
                : null,
            row.Report.ResolvedByUserId
        )).ToList();
    }

    public async Task<FaultResult> InTransactionAsync(
        Func<Task<FaultResult>> action)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var result = await action();
        await transaction.CommitAsync();

        return result;
    }
}

