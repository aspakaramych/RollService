using Moq;
using RollService.Core.DTOs;
using RollService.Core.Entities;
using RollService.Core.Interfaces;
using Xunit;

namespace RollService.Tests;

public class RollServiceTests
{
    private readonly Mock<IRollRepository> _rollRepoMock;
    private readonly Mock<IDapperRollRepository> _dapperRepoMock;
    private readonly Infrastructure.Services.RollService _service;

    public RollServiceTests()
    {
        _rollRepoMock = new Mock<IRollRepository>();
        _dapperRepoMock = new Mock<IDapperRollRepository>();
        _service = new Infrastructure.Services.RollService(_rollRepoMock.Object, _dapperRepoMock.Object);
    }
    
    [Fact]
    public async Task AddAsync_ShouldReturnValidResponse_WhenRollIsCreated()
    {
        var dto = new RollCreateDto { Length = 10, Weight = 100, CreatedDate = DateTime.UtcNow };
        
        var result = await _service.AddAsync(dto);
        
        Assert.Equal(dto.Length, result.Length);
        Assert.Equal(dto.Weight, result.Weight);
        Assert.NotEqual(Guid.Empty, result.Id);
        _rollRepoMock.Verify(r => r.AddAsync(It.IsAny<Roll>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowKeyNotFound_WhenRollDoesNotExist()
    {
        var rollId = Guid.NewGuid();
        _rollRepoMock.Setup(r => r.GetByIdAsync(rollId)).ReturnsAsync((Roll)null!);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(rollId));
    }

    [Fact]
    public async Task DeleteAsync_ShouldSetDeletedDate_WhenRollExists()
    {
        var rollId = Guid.NewGuid();
        var existingRoll = new Roll { Id = rollId, CreatedDate = DateTime.UtcNow };
        _rollRepoMock.Setup(r => r.GetByIdAsync(rollId)).ReturnsAsync(existingRoll);

        var result = await _service.DeleteAsync(rollId);

        Assert.NotNull(result.DeletedDate);
        _rollRepoMock.Verify(r => r.UpdateAsync(It.Is<Roll>(r => r.DeletedDate != null)), Times.Once);
    }

    [Fact]
    public async Task GetMeansStatisticAsync_ShouldMapDapperResultToDto()
    {
        var startDate = DateTime.UtcNow.AddDays(-1);
        var endDate = DateTime.UtcNow;
        var mockStats = new MeansStatistic { MeanLength = 15.5m, MeanWeight = 150.2m };
        
        _dapperRepoMock.Setup(d => d.GetMeansStatisticAsync(startDate, endDate))
            .ReturnsAsync(mockStats);

        var result = await _service.GetMeansStatisticAsync(startDate, endDate);

        Assert.Equal(15.5m, result.MeanLength);
        Assert.Equal(150.2m, result.MeanWeight);
    }

    [Fact]
    public async Task GetSumWeightAsync_ShouldReturnCorrectSum()
    {
        var mockSum = new SumWeight { Sum = 500.5m };
        _dapperRepoMock.Setup(d => d.GetSumWeightAsync(It.IsAny<DateTime?>(), It.IsAny<DateTime?>()))
            .ReturnsAsync(mockSum);

        var result = await _service.GetSumWeightAsync(null, null);

        Assert.Equal(500.5m, result.Sum);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfResponses()
    {
        var filter = new FilterQuery();
        var mockRolls = new List<Roll> 
        { 
            new Roll { Id = Guid.NewGuid(), Length = 1, Weight = 10 },
            new Roll { Id = Guid.NewGuid(), Length = 2, Weight = 20 }
        };
        _dapperRepoMock.Setup(d => d.GetAllWithFiltersAsync(filter)).ReturnsAsync(mockRolls);

        var result = await _service.GetAllAsync(filter);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Length == 1);
    }
}