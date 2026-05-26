using GreenPaws.Business.DTOs.Promotion;

namespace GreenPaws.Business.Services;

public interface IPromotionService
{
    Task<List<PromotionDto>> GetActivePromotionsAsync();
    Task<ValidatePromotionResponse> ValidatePromotionAsync(ValidatePromotionRequest request);
}
