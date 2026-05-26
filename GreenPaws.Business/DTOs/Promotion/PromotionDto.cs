namespace GreenPaws.Business.DTOs.Promotion;

public class PromotionDto
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Discount { get; set; }
    public string DiscountType { get; set; } = string.Empty;
    public DateTimeOffset ValidFrom { get; set; }
    public DateTimeOffset ValidTo { get; set; }
    public decimal? MinOrderValue { get; set; }
}

public class ValidatePromotionRequest
{
    public string Code { get; set; } = string.Empty;
    public string? ServiceId { get; set; }
    public decimal TotalAmount { get; set; }
}

public class ValidatePromotionResponse
{
    public bool Valid { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}
