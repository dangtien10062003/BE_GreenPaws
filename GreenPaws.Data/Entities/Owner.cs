namespace GreenPaws.Data.Entities;

public class Owner
{
    public long OwnerId { get; set; }
    public long UserId { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? EmergencyContact { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
