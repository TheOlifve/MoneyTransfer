using Microsoft.EntityFrameworkCore;
using TransferService.Domain.Entities;
using TransferService.Infrastructure.Persistence.Configurations;

namespace TransferService.Infrastructure.Persistence;

public class ApplicationDbContext: DbContext
{
    public DbSet<TransferEntity> Transfers { get; set; }
    public DbSet<OutboxEntity> Outbox { get; set; }
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}