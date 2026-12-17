using Labbportalen.Domain;
using Microsoft.EntityFrameworkCore;

namespace Labbportalen.Infrastructure;

public static class ScheduleSeed
{
    public static async Task InitializeAsync(LabDbContext db)
    {
        var ids = await db.Instruments
            .Where(i => !db.Availabilities.Any(
                a => a.InstrumentId == i.Id))
            .Select(i => i.Id)
            .ToListAsync();

        foreach (var id in ids)
        {
            for (var day = 1; day <= 5; day++)
            {
                db.Availabilities.Add(new Availability
                {
                    InstrumentId = id,
                    Day = (DayOfWeek)day,
                    StartHour = 8,
                    EndHour = 17
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
