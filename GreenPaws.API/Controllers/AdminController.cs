using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Statistics;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/admin")]
public class AdminController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public AdminController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<ApiResponse<StatisticsDto>>> GetStatistics()
    {
        try
        {
            var result = await _statisticsService.GetStatisticsAsync();
            return Ok(ApiResponse<StatisticsDto>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<StatisticsDto>.ErrorResponse("STATISTICS_ERROR", ex.Message));
        }
    }
}
