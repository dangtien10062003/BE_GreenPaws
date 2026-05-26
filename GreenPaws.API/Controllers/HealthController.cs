using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.DTOs;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<ApiResponse<HealthResponse>> GetHealth()
    {
        var response = new HealthResponse
        {
            Status = "healthy",
            Timestamp = DateTimeOffset.UtcNow,
            Version = "1.0.0"
        };
        return Ok(ApiResponse<HealthResponse>.SuccessResponse(response));
    }

    [HttpGet("db")]
    public ActionResult<ApiResponse<string>> TestDatabase(
        [FromServices] GreenPaws.Data.GreenPawsDbContext context)
    {
        try
        {
            var canConnect = context.Database.CanConnect();
            if (canConnect)
            {
                var serviceCount = context.Services.Count();
                return Ok(ApiResponse<string>.SuccessResponse(
                    $"Database connected! Found {serviceCount} services."));
            }
            return BadRequest(ApiResponse<string>.ErrorResponse("DB_ERROR", "Cannot connect to database"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.ErrorResponse("DB_ERROR", ex.Message));
        }
    }
}

public class HealthResponse
{
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset Timestamp { get; set; }
    public string Version { get; set; } = string.Empty;
}
