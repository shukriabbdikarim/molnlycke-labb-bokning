using Labbportalen.Domain;

namespace Labbportalen.Application;

public interface IBookingHistoryStore
{
    Task<List<BookingDto>> GetOwnAsync(int userId);

    Task<BookingDto?> GetAccessibleAsync(
        int id, int userId, string role);

    Task<bool> CancelOwnAsync(
        int id, int userId, DateTime nowUtc);
}

public class BookingHistoryService
{
    private readonly IBookingHistoryStore _store;

    public BookingHistoryService(IBookingHistoryStore store)
    {
        _store = store;
    }

    public Task<List<BookingDto>> GetOwnAsync(int userId)
    {
        return _store.GetOwnAsync(userId);
    }

    public Task<BookingDto?> GetAccessibleAsync(
        int id, int userId, string role)
    {
        return _store.GetAccessibleAsync(id, userId, role);
    }

    public async Task<BookingResult> CancelAsync(
        int id, int userId, string role)
    {
        if (role != Roles.Researcher)
            return new BookingResult(403, "Åtgärden är inte tillåten.");

        var booking = await _store.GetAccessibleAsync(
            id, userId, Roles.Researcher);

        if (booking is null)
            return new BookingResult(404, "Bokningen finns inte.");

        if (booking.Start <= DateTimeOffset.UtcNow)
            return new BookingResult(
                409, "Bokningen har redan startat.");

        if (booking.Status != BookingStatus.Confirmed &&
            booking.Status != BookingStatus.Pending)
            return new BookingResult(
                409, "Bokningen kan inte avbokas.");

        var cancelled = await _store.CancelOwnAsync(
            id, userId, DateTime.UtcNow);

        if (!cancelled)
            return new BookingResult(
                409, "Bokningen kan inte längre avbokas.");

        return new BookingResult(204, "Bokningen har avbokats.");
    }
}
