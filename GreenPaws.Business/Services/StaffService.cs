using GreenPaws.Business.DTOs.Staff;
using GreenPaws.Data;
using Microsoft.EntityFrameworkCore;

namespace GreenPaws.Business.Services;

public class StaffService : IStaffService
{
    private readonly GreenPawsDbContext _context;

    public StaffService(GreenPawsDbContext context)
    {
        _context = context;
    }

    public async Task<List<StaffDto>> GetStaffAsync(string? serviceId, bool? available)
    {
        var vets = await _context.Vets
            .Include(v => v.User)
            .Where(v => v.IsActive && (!available.HasValue || available.Value))
            .ToListAsync();

        return vets.Select(v => new StaffDto
        {
            Id = v.VetId.ToString(),
            Name = v.User?.DisplayName ?? "N/A",
            Role = "Veterinarian",
            Specialty = v.Specialties,
            Experience = "5+ năm",
            Rating = 4.8m
        }).ToList();
    }
}
