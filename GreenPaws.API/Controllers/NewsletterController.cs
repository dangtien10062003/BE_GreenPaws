using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Contact;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class NewsletterController : ControllerBase
{
    private readonly IContactService _contactService;

    public NewsletterController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpPost("subscribe")]
    public async Task<ActionResult<ApiResponse<string>>> Subscribe([FromBody] NewsletterRequest request)
    {
        try
        {
            await _contactService.SubscribeNewsletterAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse("Đăng ký thành công! Kiểm tra email để xác nhận."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.ErrorResponse("SUBSCRIBE_ERROR", ex.Message));
        }
    }
}
