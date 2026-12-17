using System.ComponentModel.DataAnnotations;
using Labbportalen.Domain;

namespace Labbportalen.Application;

public class CreateFaultReportRequest
{
    [Range(1, int.MaxValue)]
    public int InstrumentId { get; set; }

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}

public record FaultResult(
    int StatusCode,
    string Message,
    int? FaultReportId = null
);

public record FaultReportDto(
    int Id,
    int InstrumentId,
    string InstrumentName,
    string ResearcherName,
    string Description,
    DateTime ReportedAtUtc,
    DateTime? ResolvedAtUtc,
    int? ResolvedByUserId
);

public interface IFaultStore
{
    Task<Instrument?> FindInstrumentAsync(int id);

    Task<int> ReportAsync(
        FaultReport report, Instrument instrument);

    Task<List<FaultReportDto>> ListAsync(int managerId);

    Task<FaultResult> InTransactionAsync(
        Func<Task<FaultResult>> action);
}

public class FaultService
{
    private readonly IFaultStore _store;

    public FaultService(IFaultStore store)
    {
        _store = store;
    }

    public Task<List<FaultReportDto>> ListAsync(int managerId)
    {
        return _store.ListAsync(managerId);
    }

    public Task<FaultResult> CreateAsync(
        int userId, string role, CreateFaultReportRequest request)
    {
        if (role != Roles.Researcher)
            return Task.FromResult(new FaultResult(
                403, "Åtgärden är inte tillåten."));

        if (string.IsNullOrWhiteSpace(request.Description) ||
            request.Description.Length > 1000)
            return Task.FromResult(new FaultResult(
                400, "En giltig felbeskrivning krävs."));

        return _store.InTransactionAsync(async () =>
        {
            var instrument = await _store.FindInstrumentAsync(
                request.InstrumentId);

            if (instrument is null ||
                instrument.Status == InstrumentStatus.Retired)
                return new FaultResult(
                    404, "Instrumentet finns inte.");

            if (instrument.Status != InstrumentStatus.Active)
                return new FaultResult(
                    409, "Instrumentet är redan ur drift.");

            var report = new FaultReport
            {
                InstrumentId = instrument.Id,
                ReportedByUserId = userId,
                Description = request.Description.Trim(),
                ReportedAtUtc = DateTime.UtcNow
            };

            var id = await _store.ReportAsync(report, instrument);

            return new FaultResult(
                201,
                "Felanmälan har registrerats. Instrumentet är nu ur drift.",
                id);
        });
    }
}
