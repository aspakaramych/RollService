using System.ComponentModel.DataAnnotations;

namespace RollService.Core.DTOs;

public class RollCreateDto
{
    [Required]
    public decimal Length { get; set; }
    [Required]
    public decimal Weight { get; set; }
    public DateTime? CreatedDate { get; set; }
}