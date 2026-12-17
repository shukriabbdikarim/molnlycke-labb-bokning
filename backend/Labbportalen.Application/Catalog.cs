using Labbportalen.Domain;

namespace Labbportalen.Application;

public record LaboratoryDto(int Id, string Name);

public record InstrumentDto(
    int Id,
    string Name,
    string Description,
    int LaboratoryId,
    string LaboratoryName,
    string Status,
    bool RequiresApproval,
    bool? HasTraining)
{
    public bool CanBook =>
        HasTraining == true && Status == InstrumentStatus.Active;
}

public interface ICatalogRepository
{
    Task<List<LaboratoryDto>> GetLaboratoriesAsync(
        int userId, string role);

    Task<List<InstrumentDto>> GetInstrumentsAsync(
        int userId, string role, int? laboratoryId);
}
