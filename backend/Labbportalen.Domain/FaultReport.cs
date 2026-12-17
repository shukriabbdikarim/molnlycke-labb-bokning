namespace Labbportalen.Domain;

public class FaultReport
{
    public int Id { get; set; }
    public int InstrumentId { get; set; }
    public int ReportedByUserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime ReportedAtUtc { get; set; }
    public int? ResolvedByUserId { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
}

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BookingId { get; set; }
    public int? FaultReportId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReadAtUtc { get; set; }
}
