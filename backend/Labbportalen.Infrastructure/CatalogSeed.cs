using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public static class CatalogSeed
{
    public static async Task InitializeAsync(LabDbContext db)
    {
        if (await db.Laboratories.AnyAsync())
            return;

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var material = new Laboratory { Name = "Materiallabb" };
        var chemistry = new Laboratory { Name = "Kemilabb" };

        db.Laboratories.AddRange(material, chemistry);
        await db.SaveChangesAsync();

        var manager = await db.Users.SingleAsync(
            u => u.Email == "labbchef@labb.example");

        var researcher = await db.Users.SingleAsync(
            u => u.Email == "forskare@labb.example");

        db.LabAssignments.Add(new LabAssignment
        {
            UserId = manager.Id,
            LaboratoryId = material.Id
        });

        var microscope = new Instrument
        {
            Name = "Mikroskop",
            Description = "Optisk analys av materialprover.",
            LaboratoryId = material.Id
        };

        var centrifuge = new Instrument
        {
            Name = "Centrifug",
            Description = "Separation av prover.",
            LaboratoryId = material.Id,
            RequiresApproval = true
        };

        var scale = new Instrument
        {
            Name = "Laboratorievåg",
            Description = "Vägning av materialprover.",
            LaboratoryId = material.Id,
            Status = InstrumentStatus.OutOfService
        };

        var spectrometer = new Instrument
        {
            Name = "Spektrofotometer",
            Description = "Analys av kemiska prover.",
            LaboratoryId = chemistry.Id
        };

        db.Instruments.AddRange(
            microscope, centrifuge, scale, spectrometer);

        await db.SaveChangesAsync();

        db.Trainings.AddRange(
            new Training
            {
                UserId = researcher.Id,
                InstrumentId = microscope.Id,
                GrantedByUserId = manager.Id,
                GrantedAtUtc = DateTime.UtcNow
            },
            new Training
            {
                UserId = researcher.Id,
                InstrumentId = centrifuge.Id,
                GrantedByUserId = manager.Id,
                GrantedAtUtc = DateTime.UtcNow
            }
        );

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}

