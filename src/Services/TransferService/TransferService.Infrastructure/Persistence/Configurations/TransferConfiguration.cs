using Microsoft.EntityFrameworkCore;
using TransferService.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace TransferService.Infrastructure.Persistence.Configurations;

public class TransferConfiguration : IEntityTypeConfiguration<TransferEntity>
{
    public void Configure(EntityTypeBuilder<TransferEntity> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Sender).
            IsRequired().
            HasMaxLength(128);
        
        builder.Property(x => x.Receiver).
            IsRequired().
            HasMaxLength(128);
        
        builder.Property(x => x.Amount).
            IsRequired().
            HasPrecision(18, 2);
        
        builder.Property(x => x.Status).
            HasConversion<string>().
            IsConcurrencyToken().
            IsRequired();

        builder.Property(x => x.CreatedAt).
            IsRequired();

        builder.Property(x => x.FailureReason).HasMaxLength(124);
    }
}