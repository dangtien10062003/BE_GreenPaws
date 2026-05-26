namespace GreenPaws.Data.Entities;

public class Invoice
{
    public long InvoiceId { get; set; }
    public long? OrderId { get; set; }
    public DateTimeOffset InvoiceDate { get; set; }
    public DateTimeOffset? DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public string Status { get; set; } = "unpaid";

    // Navigation properties
    public Order? Order { get; set; }
}
