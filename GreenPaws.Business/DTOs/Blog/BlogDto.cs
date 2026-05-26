namespace GreenPaws.Business.DTOs.Blog;

public class BlogListResponse
{
    public List<BlogPostDto> Posts { get; set; } = new();
    public BlogPaginationInfo Pagination { get; set; } = new();
}

public class BlogPostDto
{
    public string Id { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Excerpt { get; set; }
    public string? Thumbnail { get; set; }
    public string? Category { get; set; }
    public string? Author { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public string? ReadTime { get; set; }
}

public class BlogDetailDto
{
    public string Id { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Thumbnail { get; set; }
    public string? Category { get; set; }
    public List<string> Tags { get; set; } = new();
    public AuthorInfo Author { get; set; } = new();
    public DateTimeOffset PublishedAt { get; set; }
    public List<RelatedPost> RelatedPosts { get; set; } = new();
}

public class AuthorInfo
{
    public string Name { get; set; } = string.Empty;
    public string? Avatar { get; set; }
}

public class RelatedPost
{
    public string Id { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}

public class BlogPaginationInfo
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalPosts { get; set; }
}
