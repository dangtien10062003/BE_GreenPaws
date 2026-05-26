using GreenPaws.Business.DTOs.Service;
using GreenPaws.Data;
using Microsoft.EntityFrameworkCore;

namespace GreenPaws.Business.Services;

public class ServiceService : IServiceService
{
    private readonly GreenPawsDbContext _context;

    public ServiceService(GreenPawsDbContext context)
    {
        _context = context;
    }

    public async Task<List<ServiceDto>> GetServicesAsync(string? category, string? language)
    {
        var services = await _context.Services
            .Where(s => s.IsActive)
            .ToListAsync();

        return services.Select(s => new ServiceDto
        {
            Id = s.ServiceId.ToString(),
            Name = s.Name,
            Description = s.Description,
            Price = $"{s.Price:N0} VNĐ",
            Duration = $"{s.DurationMinutes} phút"
        }).ToList();
    }

    public async Task<ServiceDetailsDto?> GetServiceByIdAsync(string serviceId)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.ServiceId.ToString() == serviceId && s.IsActive);

        if (service == null)
            return null;

        return new ServiceDetailsDto
        {
            Id = service.ServiceId.ToString(),
            Name = service.Name,
            Description = service.Description,
            Steps = new List<ServiceStep>(),
            Pricing = new List<PricingTier>()
        };
    }
}
