using GreenPaws.Business.DTOs.Gallery;

namespace GreenPaws.Business.Services;

public class GalleryService : IGalleryService
{
    public async Task<GalleryResponse> GetGalleryAsync(string? category, string? type, int page, int limit)
    {
        // Mock data - thay thế bằng database query thực tế
        var items = new List<GalleryItem>
        {
            new() { Id = "img-001", Type = "image", Url = "/images/gallery/img-001.jpg", 
                    Thumbnail = "/images/gallery/thumb-001.jpg", Category = "grooming", 
                    Caption = "Bé Poodle sau khi grooming", CreatedAt = DateTimeOffset.UtcNow }
        };

        return await Task.FromResult(new GalleryResponse
        {
            Items = items,
            Pagination = new GalleryPaginationInfo { CurrentPage = page, TotalPages = 5, TotalItems = 60 }
        });
    }
}
