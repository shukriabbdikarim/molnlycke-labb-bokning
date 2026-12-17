using System.Data;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class AdminInstrumentStore : IAdminInstrumentStore
{
    private readonly LabDbContext _db;
    private readonly IFaultStore _faultStore;

    public AdminInstrumentStore(
        LabDbContext db, IFaultStore faultStore)
    {
        _db = db;
        _faultStore = faultStore;
    }

    public Task<bool> LaboratoryExistsAsync(int id)
    {
        return _db.Laboratories.AnyAsync(l => l.Id == id);
    }

    public Task<Instrument?> FindAsync(int id)
    {
        return _db.Instruments.SingleOrDefaultAsync(i => i.Id == id);
    }

    public async Task<int> CreateAsync(Instrument instrument)
    {
        _db.Instruments.Add(instrument);
        await _db.SaveChangesAsync();

        for (var day = 1; day <= 5; day++)
        {
            _db.Availabilities.Add(new Availability
            {
                InstrumentId = instrument.Id,
                Day = (DayOfWeek)day,
                StartHour = 8,
                EndHour = 17
            });
        }

        await _db.SaveChangesAsync();

        return instrument.Id;
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }

    public Task RetireAsync(
        Instrument instrument, int adminId)
    {
        return _faultStore.ChangeStatusAsync(
            instrument, InstrumentStatus.Retired, adminId);
    }

    public async Task<AdminInstrumentResult> InTransactionAsync(
        Func<Task<AdminInstrumentResult>> action)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var result = await action();
        await transaction.CommitAsync();

        return result;
    }
}
