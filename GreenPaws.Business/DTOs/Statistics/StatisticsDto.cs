namespace GreenPaws.Business.DTOs.Statistics;

public class StatisticsDto
{
    public int TotalCustomers { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageRating { get; set; }
    public decimal MonthlyGrowth { get; set; }
}
