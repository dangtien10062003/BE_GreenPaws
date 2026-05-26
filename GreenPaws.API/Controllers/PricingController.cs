using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Pricing;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PricingController : ControllerBase
{
    private readonly IPricingService _pricingService;

    public PricingController(IPricingService pricingService)
    {
        _pricingService = pricingService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PricingResponse>>> GetPricing([FromQuery] string? type)
    {
        try
        {
            var result = await _pricingService.GetPricingAsync(type);
            return Ok(ApiResponse<PricingResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<PricingResponse>.ErrorResponse("PRICING_ERROR", ex.Message));
        }
    }
}
