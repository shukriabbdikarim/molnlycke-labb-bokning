using System.Data;
using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class TrainingStore : ITrainingStore
{
    private readonly LabDbContext _db;

    public TrainingStore(LabDbContext db)
    {
        _db = db;
    }

    public Task<List<ResearcherOption>> GetResearchersAsync()
    {
        return _db.Users.AsNoTracking()
            .Where(u => u.Role == Roles.Researcher && u.IsActive)
            .OrderBy(u => u.Name)
            .Select(u => new ResearcherOption(u.Id, u.Name))
            .ToListAsync();
    }

    public async Task<List<TrainingDto>> ListAsync(
        int userId, string role)
    {
        if (role != Roles.Researcher && role != Roles.LabManager)
            return new List<TrainingDto>();

        var rows = await (
            from training in _db.Trainings.AsNoTracking()
            join instrument in _db.Instruments
                on training.InstrumentId equals instrument.Id
            join researcher in _db.Users
                on training.UserId equals researcher.Id
            where
                (role == Roles.Researcher &&
                    training.UserId == userId) ||
                (role == Roles.LabManager &&
                    _db.LabAssignments.Any(a =>
                        a.UserId == userId &&
                        a.LaboratoryId == instrument.LaboratoryId))
            orderby training.GrantedAtUtc descending
            select new
            {
                Training = training,
                ResearcherName = researcher.Name,
                InstrumentName = instrument.Name
            }
        ).ToListAsync();

        return rows.Select(row => new TrainingDto(
            row.Training.Id,
            row.Training.UserId,
            row.ResearcherName,
            row.Training.InstrumentId,
            row.InstrumentName,
            row.Training.GrantedByUserId,
            DateTime.SpecifyKind(
                row.Training.GrantedAtUtc, DateTimeKind.Utc),
            row.Training.RevokedByUserId,
            row.Training.RevokedAtUtc.HasValue
                ? DateTime.SpecifyKind(
                    row.Training.RevokedAtUtc.Value,
                    DateTimeKind.Utc)
                : null
        )).ToList();
    }

    public Task<Instrument?> FindScopedInstrumentAsync(
        int instrumentId, int managerId)
    {
        return _db.Instruments.SingleOrDefaultAsync(i =>
            i.Id == instrumentId &&
            _db.LabAssignments.Any(a =>
                a.UserId == managerId &&
                a.LaboratoryId == i.LaboratoryId));
    }

    public Task<bool> IsResearcherAsync(int userId)
    {
        return _db.Users.AnyAsync(u =>
            u.Id == userId &&
            u.Role == Roles.Researcher &&
            u.IsActive);
    }

    public Task<bool> HasActiveTrainingAsync(
        int userId, int instrumentId)
    {
        return _db.Trainings.AnyAsync(t =>
            t.UserId == userId &&
            t.InstrumentId == instrumentId &&
            t.RevokedAtUtc == null);
    }

    public Task<Training?> FindScopedTrainingAsync(
        int id, int managerId)
    {
        return _db.Trainings.AsNoTracking()
            .SingleOrDefaultAsync(t =>
                t.Id == id &&
                _db.Instruments.Any(i =>
                    i.Id == t.InstrumentId &&
                    _db.LabAssignments.Any(a =>
                        a.UserId == managerId &&
                        a.LaboratoryId == i.LaboratoryId)));
    }

    public async Task<bool> RevokeAsync(
        int id, int managerId, DateTime nowUtc)
    {
        var count = await _db.Trainings
            .Where(t => t.Id == id &&
                t.RevokedAtUtc == null &&
                _db.Instruments.Any(i =>
                    i.Id == t.InstrumentId &&
                    _db.LabAssignments.Any(a =>
                        a.UserId == managerId &&
                        a.LaboratoryId == i.LaboratoryId)))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.RevokedByUserId, (int?)managerId)
                .SetProperty(t => t.RevokedAtUtc, (DateTime?)nowUtc));

        return count == 1;
    }

    public async Task<int> AddAsync(Training training)
    {
        _db.Trainings.Add(training);
        await _db.SaveChangesAsync();

        return training.Id;
    }

    public async Task<TrainingResult> InTransactionAsync(
        Func<Task<TrainingResult>> action)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var result = await action();
        await transaction.CommitAsync();

        return result;
    }
}

