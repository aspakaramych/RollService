using Dapper;
using Microsoft.Extensions.Logging;
using RollService.Core.DTOs;
using RollService.Core.Entities;
using RollService.Core.Interfaces;
using RollService.Infrastructure.Data;

namespace RollService.Infrastructure.Repositories;

public class DapperRollRepository : IDapperRollRepository
{
    private readonly DapperDbContext _context;
    private readonly ILogger<DapperRollRepository> _logger;

    public DapperRollRepository(DapperDbContext context, ILogger<DapperRollRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Roll>> GetAllWithFiltersAsync(FilterQuery filterQuery)
    {
        var sql = @"SELECT * FROM ""Rolls""";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (filterQuery.ids?.Any() == true)
        {
            conditions.Add(@"""Id"" ANY(@Ids)");
            parameters.Add("Ids", filterQuery.ids.ToArray());
        }

        if (filterQuery.lengths?.Any() == true)
        {
            conditions.Add(@"""Length"" = ANY(@Lengths)");
            parameters.Add("Lengths", filterQuery.lengths.ToArray());
        }

        if (filterQuery.weights?.Any() == true)
        {
            conditions.Add(@"""Weight"" = ANY(@Weights)");
            parameters.Add("Weights", filterQuery.weights.ToArray());
        }

        if (filterQuery.createdAt.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", filterQuery.createdAt.Value);
        }

        if (filterQuery.deletedAt.HasValue)
        {
            conditions.Add(@"""DeletedDate"" <= @DeletedAt");
            parameters.Add("DeletedAt", filterQuery.deletedAt.Value);
        }

        if (conditions.Any())
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QueryAsync<Roll>(sql, parameters);
    }

    public async Task<IEnumerable<Roll>> GetAdditionalDataAsync(DateTime? startDate, DateTime? endDate)
    {
        var sql = @"SELECT * FROM ""Rolls""";
        sql += @" WHERE ""DeletedDate"" IS NULL";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (startDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", startDate.Value);
        }

        if (endDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" <= @CreatedDate");
            parameters.Add("CreatedDate", endDate.Value);
        }

        if (conditions.Any())
        {
            sql += string.Join(" AND ", conditions);
        }

        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QueryAsync<Roll>(sql, parameters);
    }

    public async Task<IEnumerable<Roll>> GetDeletedRollsAsync(DateTime? startDate, DateTime? endDate)
    {
        var sql = @"SELECT * FROM ""Rolls""";
        sql += @" WHERE ""DeletedDate"" IS NOT NULL";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (startDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", startDate.Value);
        }

        if (endDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" <= @CreatedDate");
            parameters.Add("CreatedDate", endDate.Value);
        }

        if (conditions.Any())
        {
            sql += string.Join(" AND ", conditions);
        }

        
        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QueryAsync<Roll>(sql, parameters);
    }

    public async Task<MeansStatistic> GetMeansStatisticAsync(DateTime? startDate, DateTime? endDate)
    {
        var sql = @"SELECT AVG(""Length"") AS ""MeanLength"", 
                    AVG(""Weight"") AS ""MeanWeight"" FROM ""Rolls""";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (startDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", startDate.Value);
        }

        if (endDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" <= @CreatedDate");
            parameters.Add("CreatedDate", endDate.Value);
        }

        if (conditions.Any())
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QuerySingleOrDefaultAsync<MeansStatistic>(sql, parameters) ?? new MeansStatistic();
    }

    public async Task<MinMaxStatistic> GetMinMaxStatisticAsync(DateTime? startDate, DateTime? endDate)
    {
        var sql = @"SELECT MIN(""Length"") AS ""MinLength"", 
                    MAX(""Length"") AS ""MaxLength"",
                    MIN(""Weight"") AS ""MinWeight"",
                    MAX(""Weight"") AS ""MaxWeight""
                    FROM ""Rolls""";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (startDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", startDate.Value);
        }

        if (endDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" <= @CreatedDate");
            parameters.Add("CreatedDate", endDate.Value);
        }

        if (conditions.Any())
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QuerySingleOrDefaultAsync<MinMaxStatistic>(sql, parameters) ?? new MinMaxStatistic();
    }

    public async Task<SumWeight> GetSumWeightAsync(DateTime? startDate, DateTime? endDate)
    {
        var sql = @"SELECT SUM(""Weight"") AS ""Sum""
                    FROM ""Rolls""";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (startDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", startDate.Value);
        }

        if (endDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" <= @CreatedDate");
            parameters.Add("CreatedDate", endDate.Value);
        }

        if (conditions.Any())
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QuerySingleOrDefaultAsync<SumWeight>(sql, parameters) ?? new SumWeight();
    }

    public async Task<DateStats> GetDateStatsAsync(DateTime? startDate, DateTime? endDate)
    {
        var sql = @"SELECT MAX(""DeletedDate"" - ""CreatedDate"") AS ""MaxDate"",
                            MIN(""DeletedDate"" - ""CreatedDate"") as ""MinDate""
                    FROM ""Rolls""";
        sql += @" WHERE ""DeletedDate"" IS NOT NULL";
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (startDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" >= @CreatedAt");
            parameters.Add("CreatedAt", startDate.Value);
        }

        if (endDate.HasValue)
        {
            conditions.Add(@"""CreatedDate"" <= @CreatedDate");
            parameters.Add("CreatedDate", endDate.Value);
        }

        if (conditions.Any())
        {
            sql += string.Join(" AND ", conditions);
        }

        _logger.LogInformation($"SQL: {sql}");
        using var connection = _context.GetDbConnection();
        return await connection.QuerySingleOrDefaultAsync<DateStats>(sql, parameters) ?? new DateStats();
    }
}