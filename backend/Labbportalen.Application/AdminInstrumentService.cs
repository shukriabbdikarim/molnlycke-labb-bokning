using System.ComponentModel.DataAnnotations;
using Labbportalen.Domain;

namespace Labbportalen.Application;

public class AdminInstrumentRequest
{
    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int LaboratoryId { get; set; }

    public bool RequiresApproval { get; set; }
}

public record AdminInstrumentResult(
    int StatusCode,
    string Message,
    int? InstrumentId = null
);

public interface IAdminInstrumentStore
{
    Task<bool> LaboratoryExistsAsync(int id);

    Task<Instrument?> FindAsync(int id);

    Task<int> CreateAsync(Instrument instrument);

    Task SaveAsync();

    Task RetireAsync(Instrument instrument, int adminId);

    Task<AdminInstrumentResult> InTransactionAsync(
        Func<Task<AdminInstrumentResult>> action);
}

public class AdminInstrumentService
{
    private readonly IAdminInstrumentStore _store;

    public AdminInstrumentService(IAdminInstrumentStore store)
    {
        _store = store;
    }

    private static bool Valid(AdminInstrumentRequest request)
    {
        return !string.IsNullOrWhiteSpace(request.Name) &&
            !string.IsNullOrWhiteSpace(request.Description) &&
            request.Name.Length <= 120 &&
            request.Description.Length <= 1000;
    }

    public Task<AdminInstrumentResult> CreateAsync(
        AdminInstrumentRequest request)
    {
        if (!Valid(request))
            return Task.FromResult(new AdminInstrumentResult(
                400, "Namn och beskrivning krävs."));

        return _store.InTransactionAsync(async () =>
        {
            if (!await _store.LaboratoryExistsAsync(
                request.LaboratoryId))
                return new AdminInstrumentResult(
                    404, "Laboratoriet finns inte.");

            var instrument = new Instrument
            {
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                LaboratoryId = request.LaboratoryId,
                RequiresApproval = request.RequiresApproval,
                Status = InstrumentStatus.Active
            };

            var id = await _store.CreateAsync(instrument);

            return new AdminInstrumentResult(
                201, "Instrumentet har registrerats.", id);
        });
    }

    public Task<AdminInstrumentResult> UpdateAsync(
        int id, AdminInstrumentRequest request)
    {
        if (!Valid(request))
            return Task.FromResult(new AdminInstrumentResult(
                400, "Namn och beskrivning krävs."));

        return _store.InTransactionAsync(async () =>
        {
            var instrument = await _store.FindAsync(id);

            if (instrument is null)
                return new AdminInstrumentResult(
                    404, "Instrumentet finns inte.");

            if (instrument.Status == InstrumentStatus.Retired)
                return new AdminInstrumentResult(
                    409, "Instrumentet är taget ur bruk.");

            if (instrument.LaboratoryId != request.LaboratoryId)
                return new AdminInstrumentResult(
                    409, "Instrumentets ursprungliga laboratorium behålls.");

            instrument.Name = request.Name.Trim();
            instrument.Description = request.Description.Trim();
            instrument.RequiresApproval = request.RequiresApproval;

            await _store.SaveAsync();

            return new AdminInstrumentResult(
                204, "Instrumentet har uppdaterats.");
        });
    }

    public Task<AdminInstrumentResult> RetireAsync(
        int id, int adminId)
    {
        return _store.InTransactionAsync(async () =>
        {
            var instrument = await _store.FindAsync(id);

            if (instrument is null)
                return new AdminInstrumentResult(
                    404, "Instrumentet finns inte.");

            if (instrument.Status != InstrumentStatus.Retired)
                await _store.RetireAsync(instrument, adminId);

            return new AdminInstrumentResult(
                204, "Instrumentet har tagits ur bruk.");
        });
    }
}
