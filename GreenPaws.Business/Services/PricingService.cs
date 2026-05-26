using GreenPaws.Business.DTOs.Pricing;

namespace GreenPaws.Business.Services;

public class PricingService : IPricingService
{
    public async Task<PricingResponse> GetPricingAsync(string? type)
    {
        var response = new PricingResponse
        {
            Onetime = new List<PricingPlan>
            {
                new() { Id = "basic", Name = "Gói Basic", Price = 500000, 
                        Features = new List<string> { "Tắm gội cơ bản", "Cắt tỉa lông", "Vệ sinh tai" } }
            },
            Membership = new List<PricingPlan>
            {
                new() { Id = "premium-monthly", Name = "Gói Premium", Price = 1500000, 
                        OriginalPrice = 1800000, Discount = 15, Period = "tháng", 
                        Features = new List<string> { "Tất cả dịch vụ Basic", "Spa thảo dược", "Massage thư giãn" }, 
                        Popular = true }
            }
        };

        return await Task.FromResult(response);
    }
}
