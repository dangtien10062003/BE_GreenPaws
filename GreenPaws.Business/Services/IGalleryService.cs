using GreenPaws.Business.DTOs.Gallery;

namespace GreenPaws.Business.Services;

public interface IGalleryService
{
    Task<GalleryResponse> GetGalleryAsync(string? category, string? type, int page, int limit);
}
