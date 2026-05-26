using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Testimonial;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class TestimonialsController : ControllerBase
{
    private readonly ITestimonialService _testimonialService;

    public TestimonialsController(ITestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TestimonialDto>>>> GetTestimonials(
        [FromQuery] bool? featured,
        [FromQuery] int limit = 10)
    {
        try
        {
            var result = await _testimonialService.GetTestimonialsAsync(featured, limit);
            return Ok(ApiResponse<List<TestimonialDto>>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<TestimonialDto>>.ErrorResponse("TESTIMONIALS_ERROR", ex.Message));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<string>>> CreateTestimonial([FromBody] CreateTestimonialRequest request)
    {
        try
        {
            await _testimonialService.CreateTestimonialAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse("Cảm ơn bạn đã đánh giá!"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.ErrorResponse("CREATE_ERROR", ex.Message));
        }
    }
}
