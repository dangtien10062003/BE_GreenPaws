using GreenPaws.Business.DTOs.Statistics;
using GreenPaws.Data;
using Microsoft.EntityFrameworkCore;

namespace GreenPaws.Business.Services;

public class StatisticsService : IStatisticsService
{
    private readonly GreenPawsDbContext _context;

    public StatisticsService(GreenPawsDbContext context)
    {
        _context = context;
    }

    public async Task<StatisticsDto> GetStatisticsAsync()
    {
        var totalCustomers = await _context.Users.CountAsync(u => u.Role == "customer");
        var totalBookings = await _context.Appointments.CountAsync();
        var totalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

        return new StatisticsDto
        {
            TotalCustomers = totalCustomers,
            TotalBookings = totalBookings,
            TotalRevenue = totalRevenue,
            AverageRating = 4.8m,
            MonthlyGrowth = 15.5m
        };
    }
}
