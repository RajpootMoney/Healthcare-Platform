using Healthcare.Domain.IdentityContext.Entities;
using Healthcare.Domain.IdentityContext.ValueObjects;
using Healthcare.Domain.PatientContext.Entities;
using Healthcare.Domain.PatientContext.ValueObjects;
using Healthcare.Domain.ClinicianContext.Entities;
using Healthcare.Domain.AppointmentsContext.Entities;
using Healthcare.Domain.AppointmentsContext.ValueObjects;
using Healthcare.Domain.BillingContext.Entities;
using Healthcare.Domain.BillingContext.ValueObjects;
using Healthcare.Domain.LabContext.Entities;
using Healthcare.Domain.LabContext.ValueObjects;
using Healthcare.Domain.NotificationsContext.Entities;
using Healthcare.Domain.NotificationsContext.ValueObjects;
using Healthcare.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Healthcare.Infrastructure.Persistence.SeedData;

/// <summary>
/// Seed data for the database.
/// 
/// This creates realistic test data for all bounded contexts:
/// - 100+ Patients
/// - 50+ Doctors
/// - 300+ Appointments
/// - 200+ Lab Tests
/// - 200+ Invoices
/// - 100+ Payments
/// - 10+ Admin Users
/// </summary>
public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = new PasswordHasher<User>();

        if (context.Users.Any())
        {
            return; // Database already seeded
        }

        // Seed Users and Roles
        var users = await SeedUsers(context, passwordHasher);
        var doctors = await SeedDoctors(context, users);
        var patients = await SeedPatients(context, users);
        await SeedAppointments(context, patients, doctors);
        await SeedLabOrders(context, patients, doctors);
        await SeedInvoices(context, patients);
        await SeedNotifications(context, users);

        await context.SaveChangesAsync();
    }

    private static async Task<List<User>> SeedUsers(ApplicationDbContext context, PasswordHasher<User> passwordHasher)
    {
        var users = new List<User>();
        var roles = new[] { "Admin", "Doctor", "Patient", "Nurse", "LabTechnician" };

        // Create 10 Admin users
        for (int i = 1; i <= 10; i++)
        {
            var email = Email.Create($"admin{i}@healthcare.com");
            var user = User.Create(email, string.Empty, $"Admin User {i}", "Admin");
            user.UpdatePassword(passwordHasher.HashPassword(user, "Admin123!"));
            users.Add(user);
            context.Users.Add(user);
        }

        // Create 50 Doctor users
        for (int i = 1; i <= 50; i++)
        {
            var email = Email.Create($"doctor{i}@healthcare.com");
            var user = User.Create(email, string.Empty, $"Doctor {i}", "Doctor");
            user.UpdatePassword(passwordHasher.HashPassword(user, "Doctor123!"));
            users.Add(user);
            context.Users.Add(user);
        }

        // Create 100 Patient users
        for (int i = 1; i <= 100; i++)
        {
            var email = Email.Create($"patient{i}@healthcare.com");
            var user = User.Create(email, string.Empty, $"Patient {i}", "Patient");
            user.UpdatePassword(passwordHasher.HashPassword(user, "Patient123!"));
            users.Add(user);
            context.Users.Add(user);
        }

        // Create 20 Nurse users
        for (int i = 1; i <= 20; i++)
        {
            var email = Email.Create($"nurse{i}@healthcare.com");
            var user = User.Create(email, string.Empty, $"Nurse {i}", "Nurse");
            user.UpdatePassword(passwordHasher.HashPassword(user, "Nurse123!"));
            users.Add(user);
            context.Users.Add(user);
        }

        // Create 10 Lab Technician users
        for (int i = 1; i <= 10; i++)
        {
            var email = Email.Create($"labtech{i}@healthcare.com");
            var user = User.Create(email, string.Empty, $"Lab Tech {i}", "LabTechnician");
            user.UpdatePassword(passwordHasher.HashPassword(user, "LabTech123!"));
            users.Add(user);
            context.Users.Add(user);
        }

        await context.SaveChangesAsync();
        return users;
    }

    private static async Task<List<Doctor>> SeedDoctors(ApplicationDbContext context, List<User> users)
    {
        var doctors = new List<Doctor>();
        var doctorUsers = users.Where(u => u.Role == "Doctor").ToList();
        var specializations = new[] { "Cardiology", "Neurology", "Pediatrics", "Orthopedics", "Dermatology", "Oncology", "Psychiatry", "General Medicine" };

        for (int i = 0; i < doctorUsers.Count; i++)
        {
            var user = doctorUsers[i];
            var doctor = Doctor.Create(user.Id, $"Dr. {user.FullName}", $"License{i:D6}", $"License{i:D6}");
            
            // Add random specializations
            var specialization = new Specialization(specializations[i % specializations.Length], $"Specialization in {specializations[i % specializations.Length]}");
            doctor.AddSpecialization(specialization);
            context.Specializations.Add(specialization);

            doctors.Add(doctor);
            context.Doctors.Add(doctor);
        }

        await context.SaveChangesAsync();
        return doctors;
    }

    private static async Task<List<Patient>> SeedPatients(ApplicationDbContext context, List<User> users)
    {
        var patients = new List<Patient>();
        var patientUsers = users.Where(u => u.Role == "Patient").ToList();
        var genders = new[] { Gender.Male, Gender.Female, Gender.Other };
        var firstNames = new[] { "John", "Jane", "Michael", "Sarah", "David", "Emily", "Robert", "Jessica", "William", "Ashley" };
        var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };
        var allergies = new[] { "Penicillin", "Peanuts", "Shellfish", "Latex", "Aspirin" };
        var medications = new[] { "Aspirin", "Metformin", "Lisinopril", "Amlodipine", "Metoprolol" };

        var random = new Random();

        for (int i = 0; i < patientUsers.Count; i++)
        {
            var user = patientUsers[i];
            var dateOfBirth = DateTime.UtcNow.AddYears(-random.Next(18, 80));
            var gender = genders[random.Next(genders.Length)];
            
            var phoneNumber = PhoneNumber.Create($"{random.Next(100, 999)}{random.Next(100, 999)}{random.Next(1000, 9999)}");
            var address = Address.Create(
                $"{random.Next(100, 9999)} Main St",
                $"City{random.Next(1, 50)}",
                $"State{random.Next(1, 10)}",
                $"{random.Next(10000, 99999)}");

            var patient = Patient.Create(
                user.Id,
                firstNames[i % firstNames.Length],
                lastNames[i % lastNames.Length],
                dateOfBirth,
                gender,
                phoneNumber,
                address);

            // Add random allergies
            if (random.Next(100) < 30) // 30% chance
            {
                var allergy = new Allergy(patient, allergies[random.Next(allergies.Length)], "Moderate", "Rash");
                patient.AddAllergy(allergy);
            }

            // Add random medications
            if (random.Next(100) < 50) // 50% chance
            {
                var medication = new Medication(
                    patient,
                    medications[random.Next(medications.Length)],
                    $"{random.Next(1, 10)}mg",
                    "Daily",
                    DateTime.UtcNow.AddMonths(-random.Next(1, 12)));
                patient.AddMedication(medication);
            }

            patients.Add(patient);
            context.Patients.Add(patient);
        }

        await context.SaveChangesAsync();
        return patients;
    }

    private static async Task SeedAppointments(ApplicationDbContext context, List<Patient> patients, List<Doctor> doctors)
    {
        var random = new Random();
        var statuses = new[] { AppointmentStatus.Scheduled, AppointmentStatus.Confirmed, AppointmentStatus.Completed, AppointmentStatus.Cancelled };
        var reasons = new[] { "Regular Checkup", "Follow-up", "Emergency", "Consultation", "Surgery" };

        for (int i = 0; i < 300; i++)
        {
            var patient = patients[random.Next(patients.Count)];
            var doctor = doctors[random.Next(doctors.Count)];
            // Only create future appointments (domain validation requires this)
            var startTime = DateTime.UtcNow.AddDays(random.Next(1, 60)).AddHours(random.Next(9, 17));
            var timeSlot = TimeSlot.Create(startTime, 30);

            var appointment = Appointment.Create(
                patient.Id,
                doctor.Id,
                timeSlot,
                reasons[random.Next(reasons.Length)]);

            // Set random status using proper methods
            var status = statuses[random.Next(statuses.Length)];
            try
            {
                if (status == AppointmentStatus.Completed)
                {
                    appointment.Complete("Completed successfully");
                }
                else if (status == AppointmentStatus.Cancelled)
                {
                    appointment.Cancel("Cancelled by patient");
                }
                else if (status == AppointmentStatus.Confirmed)
                {
                    appointment.Confirm();
                }
            }
            catch
            {
                // If status change fails, leave as Scheduled
            }

            context.Appointments.Add(appointment);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedLabOrders(ApplicationDbContext context, List<Patient> patients, List<Doctor> doctors)
    {
        var random = new Random();
        var testNames = new[] { "Complete Blood Count", "Lipid Panel", "Glucose Test", "Thyroid Function", "Liver Function", "Kidney Function" };
        var testCodes = new[] { "CBC", "LIPID", "GLUC", "THYR", "LFT", "KFT" };

        for (int i = 0; i < 200; i++)
        {
            var patient = patients[random.Next(patients.Count)];
            var doctor = doctors[random.Next(doctors.Count)];
            var orderNumber = $"LAB-{DateTime.UtcNow:yyyyMMdd}-{i:D4}";

            var labOrder = LabOrder.Create(
                patient.Id,
                doctor.Id,
                null,
                orderNumber,
                "Routine lab work");

            var testIndex = random.Next(testNames.Length);
            var test = new LabTest(labOrder, testNames[testIndex], testCodes[testIndex]);
            
            // Randomly complete some tests
            if (random.Next(100) < 70)
            {
                test.MarkCollected(Guid.NewGuid());
                var result = LabResult.Create(
                    random.Next(70, 140).ToString(),
                    "mg/dL",
                    "70-100 mg/dL",
                    "Normal range",
                    false);
                test.RecordResult(result);
            }

            labOrder.AddTest(test);
            context.LabOrders.Add(labOrder);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedInvoices(ApplicationDbContext context, List<Patient> patients)
    {
        var random = new Random();
        var services = new[] { "Consultation", "Lab Test", "Procedure", "Medication", "Follow-up" };

        for (int i = 0; i < 200; i++)
        {
            var patient = patients[random.Next(patients.Count)];
            var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{i:D4}";
            var invoiceDate = DateTime.UtcNow.AddDays(-random.Next(0, 90));
            var dueDate = invoiceDate.AddDays(30);

            var invoice = Invoice.Create(
                patient.Id,
                null,
                invoiceNumber,
                invoiceDate,
                dueDate);

            // Add line items
            var itemCount = random.Next(1, 5);
            for (int j = 0; j < itemCount; j++)
            {
                var lineItem = new InvoiceLineItem(
                    invoice,
                    services[random.Next(services.Length)],
                    1,
                    random.Next(50, 500));
                invoice.AddLineItem(lineItem);
            }

            // Add payments for some invoices
            if (random.Next(100) < 60)
            {
                var payment = new Payment(
                    invoice,
                    invoice.Total * (decimal)(random.Next(50, 100) / 100.0),
                    PaymentMethod.CreditCard,
                    $"TXN-{Guid.NewGuid():N}");
                invoice.ApplyPayment(payment);
            }

            context.Invoices.Add(invoice);
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedNotifications(ApplicationDbContext context, List<User> users)
    {
        var random = new Random();
        var types = new[] { NotificationType.AppointmentReminder, NotificationType.LabResultReady, NotificationType.PaymentReceived, NotificationType.General };

        for (int i = 0; i < 150; i++)
        {
            var user = users[random.Next(users.Count)];
            var type = types[random.Next(types.Length)];
            var channel = random.Next(100) < 50 ? NotificationChannel.Email : NotificationChannel.Internal;

            var notification = Notification.Create(
                user.Id,
                type,
                channel,
                $"Notification {i}",
                $"This is a {type} notification for {user.FullName}");

            context.Notifications.Add(notification);
        }

        await context.SaveChangesAsync();
    }
}

