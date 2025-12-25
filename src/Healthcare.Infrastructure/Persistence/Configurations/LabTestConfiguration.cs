using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Healthcare.Domain.LabContext.Entities;
using Healthcare.Domain.LabContext.ValueObjects;

namespace Healthcare.Infrastructure.Persistence.Configurations;

public class LabTestConfiguration : IEntityTypeConfiguration<LabTest>
{
    public void Configure(EntityTypeBuilder<LabTest> builder)
    {
        builder.ToTable("LabTests");

        builder.HasKey(lt => lt.Id);

        builder.Property(lt => lt.TestName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(lt => lt.TestCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(lt => lt.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);

        // Configure LabResult as owned entity (value object)
        builder.OwnsOne(lt => lt.Result, result =>
        {
            result.Property(r => r.Value).HasMaxLength(100);
            result.Property(r => r.Unit).HasMaxLength(50);
            result.Property(r => r.ReferenceRange).HasMaxLength(100);
            result.Property(r => r.Notes).HasMaxLength(500);
            result.Property(r => r.IsAbnormal);
        });
    }
}

