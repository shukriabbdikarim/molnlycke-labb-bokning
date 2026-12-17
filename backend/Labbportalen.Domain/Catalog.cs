namespace Labbportalen.Domain;

public class Laboratory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class LabAssignment
{
    public int UserId { get; set; }
    public int LaboratoryId { get; set; }
}

public class Instrument
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int LaboratoryId { get; set; }
    public string Status { get; set; } = InstrumentStatus.Active;
    public bool RequiresApproval { get; set; }
}

public static class InstrumentStatus
{
    public const string Active = "Active";
    public const string OutOfService = "OutOfService";
    public const string Retired = "Retired";
}

public class Training
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int InstrumentId { get; set; }
    public int GrantedByUserId { get; set; }
    public DateTime GrantedAtUtc { get; set; }
    public int? RevokedByUserId { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
}
