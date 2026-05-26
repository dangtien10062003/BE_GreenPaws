namespace GreenPaws.Data.Entities;

public class Appointment
{
    public long AppointmentId { get; set; }
    public long PetId { get; set; }
    public long? ClinicId { get; set; }
    public long? VetId { get; set; }
    public long? ServiceId { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset? EndTime { get; set; }
    public string Status { get; set; } = "scheduled";
    public string? Notes { get; set; }
    public long? CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public Pet Pet { get; set; } = null!;
    public Clinic? Clinic { get; set; }
    public Vet? Vet { get; set; }
    public Service? Service { get; set; }
    public User? CreatedByUser { get; set; }
}
