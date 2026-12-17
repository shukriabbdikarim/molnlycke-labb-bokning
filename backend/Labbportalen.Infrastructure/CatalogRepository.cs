using Labbportalen.Application;
using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public class CatalogRepository(LabDbContext db) : ICatalogRepository
{
    public async Task<List<LaboratoryDto>> GetLaboratoriesAsync(
        int userId, string role)
    {
        var query = db.Laboratories.AsNoTracking();

        if (role == Roles.LabManager)
            query = query.Where(l => db.LabAssignments.Any(a =>
                a.UserId == userId &&
                a.LaboratoryId == l.Id));

        return await query.OrderBy(l => l.Name)
            .Select(l => new LaboratoryDto(l.Id, l.Name))
            .ToListAsync();
    }

    public async Task<List<InstrumentDto>> GetInstrumentsAsync(
        int userId, string role, int? laboratoryId)
    {
        var query = db.Instruments.AsNoTracking();

        if (role == Roles.Researcher)
            query = query.Where(i =>
                i.Status != InstrumentStatus.Retired);

        if (role == Roles.LabManager)
            query = query.Where(i => db.LabAssignments.Any(a =>
                a.UserId == userId &&
                a.LaboratoryId == i.LaboratoryId));

        if (laboratoryId.HasValue)
            query = query.Where(i =>
                i.LaboratoryId == laboratoryId.Value);

        return await (
            from instrument in query
            join lab in db.Laboratories
                on instrument.LaboratoryId equals lab.Id
            orderby instrument.Name
            select new InstrumentDto(
                instrument.Id,
                instrument.Name,
                instrument.Description,
                lab.Id,
                lab.Name,
                instrument.Status,
                instrument.RequiresApproval,
                role == Roles.Researcher
                    ? (bool?)db.Trainings.Any(t =>
                        t.UserId == userId &&
                        t.InstrumentId == instrument.Id &&
                        t.RevokedAtUtc == null)
                    : null)
        ).ToListAsync();
    }
}
