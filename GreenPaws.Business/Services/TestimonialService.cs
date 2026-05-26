using GreenPaws.Business.DTOs.Testimonial;

namespace GreenPaws.Business.Services;

public class TestimonialService : ITestimonialService
{
    public async Task<List<TestimonialDto>> GetTestimonialsAsync(bool? featured, int limit)
    {
        // Mock data
        var testimonials = new List<TestimonialDto>
        {
            new() { Id = "test-001", CustomerName = "Chị Minh Anh", PetName = "Bông", 
                    PetType = "Poodle", Rating = 5, Comment = "Dịch vụ tuyệt vời...", 
                    Verified = true, CreatedAt = DateTimeOffset.UtcNow }
        };

        return await Task.FromResult(testimonials.Take(limit).ToList());
    }

    public async Task<bool> CreateTestimonialAsync(CreateTestimonialRequest request)
    {
        // Lưu vào database
        return await Task.FromResult(true);
    }
}
