using GreenPaws.Business.DTOs.Blog;

namespace GreenPaws.Business.Services;

public class BlogService : IBlogService
{
    public async Task<BlogListResponse> GetBlogsAsync(string? category, int page, int limit, string? language)
    {
        var posts = new List<BlogPostDto>
        {
            new() { Id = "blog-001", Slug = "cach-cham-soc-long-meo", 
                    Title = "Cách chăm sóc lông mèo đúng cách", 
                    Excerpt = "Hướng dẫn chi tiết...", Category = "tips", 
                    Author = "Green Paws Team", PublishedAt = DateTimeOffset.UtcNow, 
                    ReadTime = "5 phút" }
        };

        return await Task.FromResult(new BlogListResponse
        {
            Posts = posts,
            Pagination = new BlogPaginationInfo { CurrentPage = page, TotalPages = 10, TotalPosts = 90 }
        });
    }

    public async Task<BlogDetailDto?> GetBlogBySlugAsync(string slug)
    {
        var blog = new BlogDetailDto
        {
            Id = "blog-001",
            Slug = slug,
            Title = "Cách chăm sóc lông mèo đúng cách",
            Content = "<p>Nội dung đầy đủ...</p>",
            Category = "tips",
            Tags = new List<string> { "mèo", "chăm sóc", "grooming" },
            Author = new AuthorInfo { Name = "Green Paws Team" },
            PublishedAt = DateTimeOffset.UtcNow
        };

        return await Task.FromResult(blog);
    }
}
