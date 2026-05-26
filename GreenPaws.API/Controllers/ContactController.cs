using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Contact;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<string>>> SendContact([FromBody] ContactRequest request)
    {
        try
        {
            await _contactService.SendContactAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse("Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi trong 24h."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.ErrorResponse("CONTACT_ERROR", ex.Message));
        }
    }
}
