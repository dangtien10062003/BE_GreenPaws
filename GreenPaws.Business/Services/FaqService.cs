using GreenPaws.Business.DTOs.FAQ;

namespace GreenPaws.Business.Services;

public class FaqService : IFaqService
{
    public async Task<List<FaqDto>> GetFaqsAsync(string? category, string? search)
    {
        var faqs = new List<FaqDto>
        {
            new() { Id = "faq-001", Question = "Tôi có thể hủy lịch hẹn không?", 
                    Answer = "Có, bạn có thể hủy lịch trước 24h...", 
                    Category = "booking", Order = 1 }
        };

        return await Task.FromResult(faqs);
    }
}
