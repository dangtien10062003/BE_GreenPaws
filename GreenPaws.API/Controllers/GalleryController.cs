using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Gallery;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class GalleryController : ControllerBase
{
    private readonly IGalleryService _galleryService;

    public GalleryController(IGalleryService galleryService)
    {
        _galleryService = galleryService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<GalleryResponse>>> GetGallery(
        [FromQuery] string? category,
        [FromQuery] string? type,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 12)
    {
        try
        {
            var result = await _galleryService.GetGalleryAsync(category, type, page, limit);
            return Ok(ApiResponse<GalleryResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<GalleryResponse>.ErrorResponse("GALLERY_ERROR", ex.Message));
        }
    }
}
