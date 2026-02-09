using RollService.Core.DTOs;
using RollService.Core.Entities;
using RollService.Core.Interfaces;

namespace RollService.Infrastructure.Services;

public class RollService : IRollService
{
    private readonly IRollRepository _rollRepository;
    private readonly IDapperRollRepository _dapperRollRepository;

    public RollService(IRollRepository rollRepository, IDapperRollRepository dapperRollRepository)
    {
        _rollRepository = rollRepository;
        _dapperRollRepository = dapperRollRepository;
    }

    public async Task<RollResponse> AddAsync(RollCreateDto roll)
    {
        var rollEntity = new Roll
        {
            Id = Guid.NewGuid(),
            Length = roll.Length,
            Weight = roll.Weight,
            CreatedDate = roll.CreatedDate ?? DateTime.UtcNow,
        };
        await _rollRepository.AddAsync(rollEntity);
        var response = new RollResponse
        {
            Id = rollEntity.Id,
            Length = rollEntity.Length,
            Weight = rollEntity.Weight,
            CreatedDate = rollEntity.CreatedDate,
            DeletedDate = rollEntity.DeletedDate ?? null
        };
        return response;
    }

    public async Task<RollResponse> DeleteAsync(Guid id)
    {
        var roll = await _rollRepository.GetByIdAsync(id);
        if (roll == null)
        {
            throw new KeyNotFoundException($"Roll with id {id} not found.");
        }

        roll.DeletedDate = DateTime.UtcNow;
        await _rollRepository.UpdateAsync(roll);
        var response = new RollResponse
        {
            Id = roll.Id,
            Length = roll.Length,
            Weight = roll.Weight,
            CreatedDate = roll.CreatedDate,
            DeletedDate = roll.DeletedDate ?? null
        };
        return response;
    }

    public async Task<ICollection<RollResponse>> GetAllAsync(FilterQuery filterQuery)
    {
        var rolls = await _dapperRollRepository.GetAllWithFiltersAsync(filterQuery);
        var response = rolls.Select(roll => new RollResponse
        {
            Id = roll.Id,
            Length = roll.Length,
            Weight = roll.Weight,
            CreatedDate = roll.CreatedDate,
            DeletedDate = roll.DeletedDate ?? null
        }).ToList();
        return response;
    }

    public async Task<ICollection<RollResponse>> GetAllAdditionalAsync(DateTime? startDate, DateTime? endDate)
    {
        var rolls = await _dapperRollRepository.GetAdditionalDataAsync(startDate, endDate);
        var response = rolls.Select(roll => new RollResponse
        {
            Id = roll.Id,
            Length = roll.Length,
            Weight = roll.Weight,
            CreatedDate = roll.CreatedDate,
            DeletedDate = roll.DeletedDate ?? null
        }).ToList();
        return response;
    }

    public async Task<ICollection<RollResponse>> GetAllDeletedAsync(DateTime? startDate, DateTime? endDate)
    {
        var rolls = await _dapperRollRepository.GetDeletedRollsAsync(startDate, endDate);
        var response = rolls.Select(roll => new RollResponse
        {
            Id = roll.Id,
            Length = roll.Length,
            Weight = roll.Weight,
            CreatedDate = roll.CreatedDate,
            DeletedDate = roll.DeletedDate ?? null
        }).ToList();
        return response;
    }

    public async Task<MeansStatisticDTO> GetMeansStatisticAsync(DateTime? startDate, DateTime? endDate)
    {
        var stats = await _dapperRollRepository.GetMeansStatisticAsync(startDate, endDate);
        var response = new MeansStatisticDTO
        {
            MeanLength = stats.MeanLength,
            MeanWeight = stats.MeanWeight,
        };
        return response;
    }

    public async Task<MinMaxStatisticDTO> GetMinMaxStatisticAsync(DateTime? startDate, DateTime? endDate)
    {
        var stats = await _dapperRollRepository.GetMinMaxStatisticAsync(startDate, endDate);
        var response = new MinMaxStatisticDTO
        {
            MaxWeight = stats.MaxWeight,
            MinWeight = stats.MinWeight,
            MaxLength = stats.MaxLength,
            MinLength = stats.MinLength,
        };
        return response;
    }

    public async Task<SumWeightDTO> GetSumWeightAsync(DateTime? startDate, DateTime? endDate)
    {
        var stats = await _dapperRollRepository.GetSumWeightAsync(startDate, endDate);
        var response = new SumWeightDTO
        {
            Sum = stats.Sum,
        };
        return response;
    }

    public async Task<DateStatisticDTO> GetDateStatsAsync(DateTime? startDate, DateTime? endDate)
    {
        var stats = await _dapperRollRepository.GetDateStatsAsync(startDate, endDate);
        var response = new DateStatisticDTO
        {
            MinDate = stats.MinDate,
            MaxDate = stats.MinDate,
        };
        return response;
    }
}