namespace GreenPaws.Business.DTOs.Gallery;

public class GalleryResponse
{
    public List<GalleryItem> Items { get; set; } = new();
    public GalleryPaginationInfo Pagination { get; set; } = new();
}

public class GalleryItem
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Thumbnail { get; set; }
    public string? Category { get; set; }
    public string? Caption { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class GalleryPaginationInfo
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
}
