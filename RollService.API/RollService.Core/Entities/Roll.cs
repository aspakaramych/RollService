namespace RollService.Core.Entities;

public class Roll
{
    public Guid Id { get; set; }
    public decimal Length { get; set; }
    public decimal Weight { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedDate { get; set; }
}