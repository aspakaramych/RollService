namespace RollService.Core.DTOs;

public record FilterQuery(
    Guid[]? ids = null,
    decimal[]? lengths = null,
    decimal[]? weights = null,
    DateTime? createdAt = null,
    DateTime? deletedAt = null);