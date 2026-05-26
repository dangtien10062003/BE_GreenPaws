using GreenPaws.Business.DTOs.Service;

namespace GreenPaws.Business.Services;

public interface IServiceService
{
    Task<List<ServiceDto>> GetServicesAsync(string? category, string? language);
    Task<ServiceDetailsDto?> GetServiceByIdAsync(string serviceId);
}
