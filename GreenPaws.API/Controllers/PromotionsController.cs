using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Promotion;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionService _promotionService;

    public PromotionsController(IPromotionService promotionService)
    {
        _promotionService = promotionService;
    }

    [HttpGet("active")]
    public async Task<ActionResult<ApiResponse<List<PromotionDto>>>> GetActivePromotions()
    {
        try
        {
            var result = await _promotionService.GetActivePromotionsAsync();
            return Ok(ApiResponse<List<PromotionDto>>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<PromotionDto>>.ErrorResponse("PROMOTIONS_ERROR", ex.Message));
        }
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ApiResponse<ValidatePromotionResponse>>> ValidatePromotion(
        [FromBody] ValidatePromotionRequest request)
    {
        try
        {
            var result = await _promotionService.ValidatePromotionAsync(request);
            return Ok(ApiResponse<ValidatePromotionResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<ValidatePromotionResponse>.ErrorResponse("VALIDATE_ERROR", ex.Message));
        }
    }
}
