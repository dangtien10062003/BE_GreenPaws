using GreenPaws.Business.DTOs.Testimonial;

namespace GreenPaws.Business.Services;

public interface ITestimonialService
{
    Task<List<TestimonialDto>> GetTestimonialsAsync(bool? featured, int limit);
    Task<bool> CreateTestimonialAsync(CreateTestimonialRequest request);
}
