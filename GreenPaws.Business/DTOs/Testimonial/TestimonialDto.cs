namespace GreenPaws.Business.DTOs.Testimonial;

public class TestimonialDto
{
    public string Id { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? PetName { get; set; }
    public string? PetType { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string? PetPhoto { get; set; }
    public bool Verified { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class CreateTestimonialRequest
{
    public string BookingId { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public List<string>? Photos { get; set; }
}
