using System.ComponentModel.DataAnnotations;
using Labbportalen.Domain;

namespace Labbportalen.Application;

public class GrantTrainingRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int InstrumentId { get; set; }
}

public record ResearcherOption(int Id, string Name);

public record TrainingDto(
    int Id,
    int UserId,
    string ResearcherName,
    int InstrumentId,
    string InstrumentName,
    int GrantedByUserId,
    DateTime GrantedAtUtc,
    int? RevokedByUserId,
    DateTime? RevokedAtUtc
);

public record TrainingResult(
    int StatusCode,
    string Message,
    int? TrainingId = null
);

public interface ITrainingStore
{
    Task<List<ResearcherOption>> GetResearchersAsync();

    Task<List<TrainingDto>> ListAsync(int userId, string role);

    Task<Instrument?> FindScopedInstrumentAsync(
        int instrumentId, int managerId);

    Task<bool> IsResearcherAsync(int userId);

    Task<bool> HasActiveTrainingAsync(
        int userId, int instrumentId);

    Task<Training?> FindScopedTrainingAsync(
        int id, int managerId);

    Task<bool> RevokeAsync(
        int id, int managerId, DateTime nowUtc);

    Task<int> AddAsync(Training training);

    Task<TrainingResult> InTransactionAsync(
        Func<Task<TrainingResult>> action);
}

public class TrainingService
{
    private readonly ITrainingStore _store;

    public TrainingService(ITrainingStore store)
    {
        _store = store;
    }

    public Task<List<ResearcherOption>> GetResearchersAsync()
    {
        return _store.GetResearchersAsync();
    }

    public Task<List<TrainingDto>> ListAsync(
        int userId, string role)
    {
        return _store.ListAsync(userId, role);
    }

    public Task<TrainingResult> RevokeAsync(
        int id, int managerId, string role)
    {
        if (role != Roles.LabManager)
            return Task.FromResult(new TrainingResult(
                403, "Åtgärden är inte tillåten."));

        return _store.InTransactionAsync(async () =>
        {
            var training = await _store.FindScopedTrainingAsync(
                id, managerId);

            if (training is null)
                return new TrainingResult(
                    404, "Utbildningen finns inte.");

            if (training.RevokedAtUtc.HasValue)
                return new TrainingResult(
                    409, "Utbildningen är redan återkallad.");

            var revoked = await _store.RevokeAsync(
                id, managerId, DateTime.UtcNow);

            if (!revoked)
                return new TrainingResult(
                    409, "Utbildningen kunde inte återkallas.");

            return new TrainingResult(
                204, "Utbildningsbehörigheten har återkallats.");
        });
    }

    public Task<TrainingResult> GrantAsync(
        int managerId, string role, GrantTrainingRequest request)
    {
        if (role != Roles.LabManager)
            return Task.FromResult(new TrainingResult(
                403, "Åtgärden är inte tillåten."));

        return _store.InTransactionAsync(async () =>
        {
            var instrument = await _store.FindScopedInstrumentAsync(
                request.InstrumentId, managerId);

            if (instrument is null)
                return new TrainingResult(
                    404, "Instrumentet finns inte.");

            if (instrument.Status == InstrumentStatus.Retired)
                return new TrainingResult(
                    409, "Instrumentet är taget ur bruk.");

            if (!await _store.IsResearcherAsync(request.UserId))
                return new TrainingResult(
                    404, "Forskaren finns inte.");

            if (await _store.HasActiveTrainingAsync(
                request.UserId, request.InstrumentId))
                return new TrainingResult(
                    409, "Utbildningen finns redan registrerad.");

            var training = new Training
            {
                UserId = request.UserId,
                InstrumentId = request.InstrumentId,
                GrantedByUserId = managerId,
                GrantedAtUtc = DateTime.UtcNow
            };

            var id = await _store.AddAsync(training);

            return new TrainingResult(
                201, "Utbildningsbehörigheten har registrerats.", id);
        });
    }
}

