namespace Labbportalen.Application;

public record NotificationDto(
    int Id,
    int BookingId,
    string InstrumentName,
    DateTime BookingStart,
    DateTime BookingEnd,
    string Message,
    DateTime CreatedAtUtc,
    DateTime? ReadAtUtc
);

public interface INotificationStore
{
    Task<List<NotificationDto>> GetOwnAsync(int userId);

    Task<bool> MarkReadAsync(
        int id, int userId, DateTime nowUtc);
}

public class NotificationService
{
    private readonly INotificationStore _store;

    public NotificationService(INotificationStore store)
    {
        _store = store;
    }

    public Task<List<NotificationDto>> GetOwnAsync(int userId)
    {
        return _store.GetOwnAsync(userId);
    }

    public Task<bool> MarkReadAsync(int id, int userId)
    {
        return _store.MarkReadAsync(id, userId, DateTime.UtcNow);
    }
}
