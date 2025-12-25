using Microsoft.EntityFrameworkCore;
using Healthcare.Domain.IdentityContext.Entities;
using Healthcare.Domain.PatientContext.Entities;
using Healthcare.Domain.ClinicianContext.Entities;
using Healthcare.Domain.AppointmentsContext.Entities;
using Healthcare.Domain.BillingContext.Entities;
using Healthcare.Domain.LabContext.Entities;
using Healthcare.Domain.NotificationsContext.Entities;

namespace Healthcare.Infrastructure.Persistence;

/// <summary>
/// Application database context using EF Core.
/// 
/// SOLID Principles:
/// - Single Responsibility: Manages database context and entity configurations
/// 
/// This is the infrastructure layer's implementation of data access.
/// In a microservices architecture, each bounded context would have its own database.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // IdentityContext
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }

    // PatientContext
    public DbSet<Patient> Patients { get; set; }
    public DbSet<MedicalHistory> MedicalHistories { get; set; }
    public DbSet<Allergy> Allergies { get; set; }
    public DbSet<Medication> Medications { get; set; }

    // ClinicianContext
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Nurse> Nurses { get; set; }
    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<Schedule> Schedules { get; set; }

    // AppointmentsContext
    public DbSet<Appointment> Appointments { get; set; }

    // BillingContext
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }

    // LabContext
    public DbSet<LabOrder> LabOrders { get; set; }
    public DbSet<LabTest> LabTests { get; set; }

    // NotificationsContext
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Seed data will be added in a separate configuration
    }
}

