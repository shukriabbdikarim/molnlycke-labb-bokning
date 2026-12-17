using Labbportalen.Domain;

namespace Labbportalen.Application;

public record ManagerBookingDto(
    int Id,
    string ResearcherName,
    string InstrumentName,
    DateTimeOffset Start,
    DateTimeOffset End,
    string Status,
    bool IsAffected
);

public class ApprovalDetails
{
    public Booking Booking { get; init; } = null!;
    public Instrument Instrument { get; init; } = null!;
    public User Researcher { get; init; } = null!;
}

public interface IBookingApprovalStore
{
    Task<List<ManagerBookingDto>> ListAsync(
        int managerId, bool pendingOnly);

    Task<ApprovalDetails?> FindScopedAsync(
        int id, int managerId);

    Task<bool> HasTrainingAsync(int userId, int instrumentId);

    Task<List<Availability>> GetScheduleAsync(int instrumentId);

    Task<bool> HasOverlapAsync(Booking booking);

    Task<bool> SetStatusAsync(int id, string status);

    Task<BookingResult> InTransactionAsync(
        Func<Task<BookingResult>> action);
}

public class BookingApprovalService
{
    private readonly IBookingApprovalStore _store;

    public BookingApprovalService(IBookingApprovalStore store)
    {
        _store = store;
    }

    public Task<List<ManagerBookingDto>> ListAsync(
        int managerId, bool pendingOnly)
    {
        return _store.ListAsync(managerId, pendingOnly);
    }

    public Task<BookingResult> DecideAsync(
        int id, int managerId, string role, bool approve)
    {
        if (role != Roles.LabManager)
            return Task.FromResult(
                new BookingResult(403, "Åtgärden är inte tillåten."));

        return _store.InTransactionAsync(async () =>
        {
            var details = await _store.FindScopedAsync(id, managerId);

            if (details is null)
                return new BookingResult(404, "Bokningen finns inte.");

            var booking = details.Booking;

            if (booking.Status != BookingStatus.Pending)
                return new BookingResult(
                    409, "Bokningen inväntar inte godkännande.");

            if (approve)
            {
                if (details.Instrument.Status != InstrumentStatus.Active)
                    return new BookingResult(
                        409, "Instrumentet är inte i drift.");

                if (!details.Researcher.IsActive ||
                    details.Researcher.Role != Roles.Researcher ||
                    !await _store.HasTrainingAsync(
                        booking.UserId, booking.InstrumentId))
                    return new BookingResult(
                        409, "Forskaren saknar giltig behörighet.");

                var start = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        booking.StartUtc, DateTimeKind.Utc));

                var end = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        booking.EndUtc, DateTimeKind.Utc));

                var error = BookingRules.Validate(
                    start, end, DateTimeOffset.UtcNow);

                if (error is not null)
                    return new BookingResult(409, error);

                var schedule = await _store.GetScheduleAsync(
                    booking.InstrumentId);

                if (!BookingRules.WithinAvailability(
                    start, end, schedule))
                    return new BookingResult(
                        409, "Tiden ligger utanför öppettiderna.");

                if (await _store.HasOverlapAsync(booking))
                    return new BookingResult(
                        409, "Tiden överlappar en annan bokning.");
            }

            var status = approve
                ? BookingStatus.Confirmed
                : BookingStatus.Rejected;

            if (!await _store.SetStatusAsync(id, status))
                return new BookingResult(
                    409, "Bokningen har redan ändrats.");

            return new BookingResult(204, "Beslutet har sparats.");
        });
    }
}

