using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.FAQ;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FaqsController : ControllerBase
{
    private readonly IFaqService _faqService;

    public FaqsController(IFaqService faqService)
    {
        _faqService = faqService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<FaqDto>>>> GetFaqs(
        [FromQuery] string? category,
        [FromQuery] string? search)
    {
        try
        {
            var result = await _faqService.GetFaqsAsync(category, search);
            return Ok(ApiResponse<List<FaqDto>>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<FaqDto>>.ErrorResponse("FAQS_ERROR", ex.Message));
        }
    }
}
