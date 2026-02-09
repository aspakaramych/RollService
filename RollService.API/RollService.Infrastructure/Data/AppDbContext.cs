using Microsoft.EntityFrameworkCore;
using RollService.Core.Entities;

namespace RollService.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Roll> Rolls { get; set; }
}