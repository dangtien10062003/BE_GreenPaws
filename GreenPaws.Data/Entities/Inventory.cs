namespace GreenPaws.Data.Entities;

public class Inventory
{
    public long InventoryId { get; set; }
    public long ProductId { get; set; }
    public long? SupplierId { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public DateTimeOffset? LastReceivedAt { get; set; }

    // Navigation properties
    public Product Product { get; set; } = null!;
    public Supplier? Supplier { get; set; }
}
