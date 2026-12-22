using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransferService.Domain.Entities;

namespace TransferService.Infrastructure.Persistence.Configurations;

public class OutboxConfiguration: IEntityTypeConfiguration<OutboxEntity>
{
    public void Configure(EntityTypeBuilder<OutboxEntity> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasOne<TransferEntity>().
            WithMany().
            HasForeignKey(x => x.TransferId);
        
        builder.Property(x => x.CreatedAt).
            IsRequired();

        builder.Property(x => x.EventType).
            HasConversion<string>().
            IsRequired();
        
        builder.Property(x => x.Payload).
            HasMaxLength(1024).
            HasColumnType("jsonb").
            IsRequired();
        
        builder.Property(x => x.PublishedAt).
            IsRequired(false);
    }
}