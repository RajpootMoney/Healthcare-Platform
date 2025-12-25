using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Healthcare.Domain.AppointmentsContext.Entities;
using Healthcare.Domain.AppointmentsContext.ValueObjects;

namespace Healthcare.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);

        builder.OwnsOne(a => a.TimeSlot, ts =>
        {
            ts.Property(t => t.StartTime).IsRequired();
            ts.Property(t => t.EndTime).IsRequired();
        });

        builder.Property(a => a.Reason)
            .HasMaxLength(500);

        builder.Property(a => a.Notes)
            .HasMaxLength(1000);

        builder.Property(a => a.DurationMinutes)
            .IsRequired();
    }
}

