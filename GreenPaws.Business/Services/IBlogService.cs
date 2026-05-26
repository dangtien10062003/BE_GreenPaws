using GreenPaws.Business.DTOs.Blog;

namespace GreenPaws.Business.Services;

public interface IBlogService
{
    Task<BlogListResponse> GetBlogsAsync(string? category, int page, int limit, string? language);
    Task<BlogDetailDto?> GetBlogBySlugAsync(string slug);
}
