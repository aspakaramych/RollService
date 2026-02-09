namespace RollService.Core.DTOs;

public class RollResponse
{
    public Guid Id { get; set; }
    public decimal Length { get; set; }
    public decimal Weight { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
}