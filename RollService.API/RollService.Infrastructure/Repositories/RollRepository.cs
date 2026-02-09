using RollService.Infrastructure.Data;
using RollService.Core.Entities;
using RollService.Core.Interfaces;

namespace RollService.Infrastructure.Repositories;

public class RollRepository : Repository<Roll>, IRollRepository
{
    public RollRepository(AppDbContext context) : base(context)
    {
    }
}