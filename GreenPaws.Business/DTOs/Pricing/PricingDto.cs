namespace GreenPaws.Business.DTOs.Pricing;

public class PricingResponse
{
    public List<PricingPlan> Onetime { get; set; } = new();
    public List<PricingPlan> Membership { get; set; } = new();
}

public class PricingPlan
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public int? Discount { get; set; }
    public string Currency { get; set; } = "VND";
    public string? Period { get; set; }
    public List<string> Features { get; set; } = new();
    public bool Popular { get; set; }
}
