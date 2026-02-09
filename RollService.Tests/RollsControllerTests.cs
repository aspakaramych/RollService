using System.Net;
using System.Net.Http.Json;
using Moq;
using RollService.Core.DTOs;
using RollService.Core.Interfaces;
using Xunit;

namespace RollService.Tests;

public class RollsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly Mock<IRollService> _serviceMock;

    public RollsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _serviceMock = factory.RollServiceMock;
    }

    [Fact]
    public async Task GetMean_ShouldReturnOk_WithData()
    {
        var expectedStats = new MeansStatisticDTO { MeanLength = 10.5m, MeanWeight = 100m };
        _serviceMock
            .Setup(s => s.GetMeansStatisticAsync(It.IsAny<DateTime?>(), It.IsAny<DateTime?>()))
            .ReturnsAsync(expectedStats);

        var response = await _client.GetAsync("/api/Rolls/rolls/stats/mean");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<MeansStatisticDTO>();
        Assert.NotNull(result);
        Assert.Equal(expectedStats.MeanLength, result.MeanLength);
    }

    [Fact]
    public async Task Create_ShouldReturn201_WhenModelIsValid()
    {
        var dto = new RollCreateDto { Length = 5, Weight = 50 };
        var createdResponse = new RollResponse { Id = Guid.NewGuid(), Length = 5, Weight = 50 };
        
        _serviceMock
            .Setup(s => s.AddAsync(It.IsAny<RollCreateDto>()))
            .ReturnsAsync(createdResponse);

        var response = await _client.PostAsJsonAsync("/api/Rolls/rolls", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<RollResponse>();
        Assert.Equal(createdResponse.Id, result?.Id);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenServiceThrowsException()
    {
        var rollId = Guid.NewGuid();
        _serviceMock
            .Setup(s => s.DeleteAsync(rollId))
            .ThrowsAsync(new KeyNotFoundException("Not found"));

        var response = await _client.DeleteAsync($"/api/Rolls/rolls/{rollId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}