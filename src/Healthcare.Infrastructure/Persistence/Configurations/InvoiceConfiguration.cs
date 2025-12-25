using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Healthcare.Domain.BillingContext.Entities;
using Healthcare.Domain.BillingContext.ValueObjects;

namespace Healthcare.Infrastructure.Persistence.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.InvoiceDate)
            .IsRequired();

        builder.Property(i => i.DueDate)
            .IsRequired();

        builder.Property(i => i.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(i => i.Subtotal)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(i => i.Tax)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(i => i.Total)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Configure Insurance as owned entity (value object)
        builder.OwnsOne(i => i.Insurance, insurance =>
        {
            insurance.Property(ins => ins.ProviderName).HasMaxLength(200);
            insurance.Property(ins => ins.PolicyNumber).HasMaxLength(50);
            insurance.Property(ins => ins.GroupNumber).HasMaxLength(50);
            insurance.Property(ins => ins.CoveragePercentage).HasColumnType("decimal(5,2)");
        });

        builder.HasMany(i => i.LineItems)
            .WithOne(li => li.Invoice)
            .HasForeignKey(li => li.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.Payments)
            .WithOne(p => p.Invoice)
            .HasForeignKey(p => p.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

