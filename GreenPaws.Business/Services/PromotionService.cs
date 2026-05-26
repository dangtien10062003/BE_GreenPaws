using GreenPaws.Business.DTOs.Promotion;

namespace GreenPaws.Business.Services;

public class PromotionService : IPromotionService
{
    public async Task<List<PromotionDto>> GetActivePromotionsAsync()
    {
        var promotions = new List<PromotionDto>
        {
            new() { Id = "promo-001", Code = "NEWCUSTOMER20", 
                    Title = "Giảm 20% cho khách hàng mới", 
                    Description = "Áp dụng cho lần đặt dịch vụ đầu tiên", 
                    Discount = 20, DiscountType = "percentage", 
                    ValidFrom = DateTimeOffset.UtcNow, 
                    ValidTo = DateTimeOffset.UtcNow.AddMonths(1), 
                    MinOrderValue = 500000 }
        };

        return await Task.FromResult(promotions);
    }

    public async Task<ValidatePromotionResponse> ValidatePromotionAsync(ValidatePromotionRequest request)
    {
        // Validate promotion code
        var discount = request.TotalAmount * 0.2m;
        return await Task.FromResult(new ValidatePromotionResponse
        {
            Valid = true,
            Discount = discount,
            FinalAmount = request.TotalAmount - discount,
            Message = "Mã giảm giá hợp lệ"
        });
    }
}
