namespace GreenPaws.Data.Entities;

public class User
{
    public long UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public byte[]? PasswordHash { get; set; }
    public string? DisplayName { get; set; }
    public string? Phone { get; set; }
    public string Role { get; set; } = "customer";
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }

    // Navigation properties
    public Owner? Owner { get; set; }
    public Vet? Vet { get; set; }
    public ICollection<Appointment> CreatedAppointments { get; set; } = new List<Appointment>();
    public ICollection<Order> CreatedOrders { get; set; } = new List<Order>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
