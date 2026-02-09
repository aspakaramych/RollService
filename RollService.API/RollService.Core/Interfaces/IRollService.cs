using RollService.Core.DTOs;
using RollService.Core.Entities;

namespace RollService.Core.Interfaces;

public interface IRollService
{
    Task<RollResponse> AddAsync(RollCreateDto roll);
    Task<RollResponse> DeleteAsync(Guid id);
    
    Task<ICollection<RollResponse>> GetAllAsync(FilterQuery filterQuery);
    
    Task<ICollection<RollResponse>> GetAllAdditionalAsync(DateTime? startDate, DateTime? endDate);
    
    Task<ICollection<RollResponse>> GetAllDeletedAsync(DateTime? startDate, DateTime? endDate);
    
    Task<MeansStatisticDTO> GetMeansStatisticAsync(DateTime? startDate, DateTime? endDate);
    
    Task<MinMaxStatisticDTO> GetMinMaxStatisticAsync(DateTime? startDate, DateTime? endDate);
    
    Task<SumWeightDTO> GetSumWeightAsync(DateTime? startDate, DateTime? endDate);
    
    Task<DateStatisticDTO> GetDateStatsAsync(DateTime? startDate, DateTime? endDate);
}