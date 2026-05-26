using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Service;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceService _serviceService;

    public ServicesController(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ServiceDto>>>> GetServices(
        [FromQuery] string? category, 
        [FromQuery] string? language)
    {
        try
        {
            var result = await _serviceService.GetServicesAsync(category, language);
            return Ok(ApiResponse<List<ServiceDto>>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<ServiceDto>>.ErrorResponse("SERVICES_ERROR", ex.Message));
        }
    }

    [HttpGet("{serviceId}")]
    public async Task<ActionResult<ApiResponse<ServiceDetailsDto>>> GetService(string serviceId)
    {
        try
        {
            var result = await _serviceService.GetServiceByIdAsync(serviceId);
            if (result == null)
                return NotFound(ApiResponse<ServiceDetailsDto>.ErrorResponse("SERVICE_NOT_FOUND", "Không tìm thấy dịch vụ"));

            return Ok(ApiResponse<ServiceDetailsDto>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<ServiceDetailsDto>.ErrorResponse("SERVICE_ERROR", ex.Message));
        }
    }
}
