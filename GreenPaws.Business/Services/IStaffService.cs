using GreenPaws.Business.DTOs.Staff;

namespace GreenPaws.Business.Services;

public interface IStaffService
{
    Task<List<StaffDto>> GetStaffAsync(string? serviceId, bool? available);
}
