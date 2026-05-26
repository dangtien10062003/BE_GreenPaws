namespace GreenPaws.Data.Entities;

public class AuditLog
{
    public long AuditId { get; set; }
    public string? ObjectType { get; set; }
    public string? ObjectId { get; set; }
    public string Action { get; set; } = string.Empty;
    public long? ChangedByUserId { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
    public string? ChangeDetails { get; set; }

    // Navigation properties
    public User? ChangedByUser { get; set; }
}
