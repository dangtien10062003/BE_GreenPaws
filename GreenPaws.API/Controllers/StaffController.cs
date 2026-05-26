using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Staff;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class StaffController : ControllerBase
{
    private readonly IStaffService _staffService;

    public StaffController(IStaffService staffService)
    {
        _staffService = staffService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<StaffDto>>>> GetStaff(
        [FromQuery] string? serviceId,
        [FromQuery] bool? available)
    {
        try
        {
            var result = await _staffService.GetStaffAsync(serviceId, available);
            return Ok(ApiResponse<List<StaffDto>>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<StaffDto>>.ErrorResponse("STAFF_ERROR", ex.Message));
        }
    }
}
