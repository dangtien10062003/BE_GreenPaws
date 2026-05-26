using Microsoft.AspNetCore.Mvc;
using GreenPaws.Business.Services;
using GreenPaws.Business.DTOs;
using GreenPaws.Business.DTOs.Blog;

namespace GreenPaws.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BlogsController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogsController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<BlogListResponse>>> GetBlogs(
        [FromQuery] string? category,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 9,
        [FromQuery] string? language = "vi")
    {
        try
        {
            var result = await _blogService.GetBlogsAsync(category, page, limit, language);
            return Ok(ApiResponse<BlogListResponse>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<BlogListResponse>.ErrorResponse("BLOGS_ERROR", ex.Message));
        }
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<BlogDetailDto>>> GetBlog(string slug)
    {
        try
        {
            var result = await _blogService.GetBlogBySlugAsync(slug);
            if (result == null)
                return NotFound(ApiResponse<BlogDetailDto>.ErrorResponse("BLOG_NOT_FOUND", "Không tìm thấy bài viết"));

            return Ok(ApiResponse<BlogDetailDto>.SuccessResponse(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<BlogDetailDto>.ErrorResponse("BLOG_ERROR", ex.Message));
        }
    }
}
