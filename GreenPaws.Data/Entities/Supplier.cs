namespace GreenPaws.Data.Entities;

public class Supplier
{
    public long SupplierId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    // Navigation properties
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
}
