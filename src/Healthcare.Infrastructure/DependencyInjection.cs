using Healthcare.Domain.Common;
using Healthcare.Domain.IdentityContext.Repositories;
using Healthcare.Domain.PatientContext.Repositories;
using Healthcare.Domain.AppointmentsContext.Repositories;
using Healthcare.Domain.ClinicianContext.Repositories;
using Healthcare.Domain.BillingContext.Repositories;
using Healthcare.Domain.LabContext.Repositories;
using Healthcare.Domain.NotificationsContext.Repositories;
using Healthcare.Infrastructure.Persistence;
using Healthcare.Infrastructure.Persistence.Repositories;
using Healthcare.Infrastructure.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Healthcare.Infrastructure;

/// <summary>
/// Dependency injection configuration for Infrastructure layer.
/// 
/// SOLID Principles:
/// - Dependency Inversion: Configures dependency injection
/// - Single Responsibility: Handles infrastructure service registration
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database Context
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection") ?? "Data Source=healthcare.db",
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<ILabOrderRepository, LabOrderRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

