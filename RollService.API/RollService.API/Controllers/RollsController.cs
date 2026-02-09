using Microsoft.AspNetCore.Mvc;
using RollService.Core.DTOs;
using RollService.Core.Interfaces;

namespace RollService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RollsController : ControllerBase
{
    private readonly IRollService _rollService;

    public RollsController(IRollService rollService)
    {
        _rollService = rollService;
    }
    
    [HttpGet("rolls")]
    public async Task<IActionResult> GetAll([FromQuery] FilterQuery filterQuery)
    {
        var rolls = await _rollService.GetAllAsync(filterQuery);
        return Ok(rolls);
    }
    
    [HttpPost("rolls")]
    public async Task<ActionResult> Create([FromBody] RollCreateDto rollCreateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var createdRoll = await _rollService.AddAsync(rollCreateDto);
        return StatusCode(201, createdRoll);
    }

    [HttpDelete("rolls/{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            var deletedRoll = await _rollService.DeleteAsync(id);
            return Ok(deletedRoll);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("rolls/stats/mean")]
    public async Task<IActionResult> GetMean([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var response = await _rollService.GetMeansStatisticAsync(startDate, endDate);
        return Ok(response);
    }
    
    [HttpGet("rolls/stats/minmax")]
    public async Task<IActionResult> GetMinMax([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var response = await _rollService.GetMinMaxStatisticAsync(startDate, endDate);
        return Ok(response);
    }
    
    [HttpGet("rolls/stats/sum-wight")]
    public async Task<IActionResult> GetSumWeight([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var response = await _rollService.GetSumWeightAsync(startDate, endDate);
        return Ok(response);
    }

    [HttpGet("rolls/stats/additional")]
    public async Task<IActionResult> GetAdditional([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var response = await _rollService.GetAllAdditionalAsync(startDate, endDate);
        return Ok(response);
    }
    
    [HttpGet("rolls/stats/deleted")]
    public async Task<IActionResult> GetDeleted([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var response = await _rollService.GetAllDeletedAsync(startDate, endDate);
        return Ok(response);
    }
    
    [HttpGet("rolls/stats/date")]
    public async Task<IActionResult> GetDate([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var response = await _rollService.GetDateStatsAsync(startDate, endDate);
        return Ok(response);
    }
}