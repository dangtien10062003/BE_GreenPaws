namespace GreenPaws.Data.Entities;

public class Order
{
    public long OrderId { get; set; }
    public long? OwnerId { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "new";
    public long? CreatedByUserId { get; set; }

    // Navigation properties
    public Owner? Owner { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
