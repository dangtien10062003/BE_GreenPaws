namespace GreenPaws.Data.Entities;

public class Vet
{
    public long VetId { get; set; }
    public long? UserId { get; set; }
    public string? LicenseNumber { get; set; }
    public string? Specialties { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
