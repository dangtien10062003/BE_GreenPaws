using GreenPaws.Business.DTOs.Statistics;

namespace GreenPaws.Business.Services;

public interface IStatisticsService
{
    Task<StatisticsDto> GetStatisticsAsync();
}
