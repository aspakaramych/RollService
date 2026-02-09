using RollService.Core.DTOs;
using RollService.Core.Entities;

namespace RollService.Core.Interfaces;

public interface IDapperRollRepository
{
    Task<IEnumerable<Roll>> GetAllWithFiltersAsync(FilterQuery filterQuery);
    Task<IEnumerable<Roll>> GetAdditionalDataAsync(DateTime? startDate, DateTime? endDate);
    
    Task<IEnumerable<Roll>> GetDeletedRollsAsync(DateTime? startDate, DateTime? endDate);
    
    Task<MeansStatistic> GetMeansStatisticAsync(DateTime? startDate, DateTime? endDate);
    
    Task<MinMaxStatistic> GetMinMaxStatisticAsync(DateTime? startDate, DateTime? endDate);
    
    Task<SumWeight> GetSumWeightAsync(DateTime? startDate, DateTime? endDate);
    
    Task<DateStats> GetDateStatsAsync(DateTime? startDate, DateTime? endDate);
}