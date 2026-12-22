using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProcessingService.Domain.Entities;

namespace ProcessingService.Infrastructure.Persistence.Configurations;

public class ProcessingConfiguration : IEntityTypeConfiguration<ProcessingEntity>
{
    public void Configure(EntityTypeBuilder<ProcessingEntity> builder)
    {
        builder.HasKey(x => x.TransferId);

        builder.Property(x => x.TransferId).ValueGeneratedNever();
        builder.Property(x => x.Status).HasConversion<string>();
        builder.HasIndex(x => x.ProcessedAt).HasFilter("\"PublishedAt\" IS NULL");
        builder.Property(x => x.FailureReason).HasMaxLength(124);
    }
}
