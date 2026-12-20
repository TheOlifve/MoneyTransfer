using Microsoft.EntityFrameworkCore;
using ProcessingService.Domain.Entities;

namespace ProcessingService.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public DbSet<ProcessingEntity> Transfers { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
