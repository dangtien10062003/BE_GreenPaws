using GreenPaws.Business.DTOs.FAQ;

namespace GreenPaws.Business.Services;

public interface IFaqService
{
    Task<List<FaqDto>> GetFaqsAsync(string? category, string? search);
}
