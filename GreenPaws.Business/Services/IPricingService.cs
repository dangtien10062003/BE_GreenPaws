using GreenPaws.Business.DTOs.Pricing;

namespace GreenPaws.Business.Services;

public interface IPricingService
{
    Task<PricingResponse> GetPricingAsync(string? type);
}
