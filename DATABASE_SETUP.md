# SQLite Database Setup

## ✅ Database Configuration

The SQLite database is **fully configured** and will be created automatically when you run the API.

### Connection String
Located in `src/Healthcare.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=healthcare.db;Cache=Shared"
}
```

### Database Location
The database file (`healthcare.db`) will be created in:
```
src/Healthcare.API/healthcare.db
```

### Automatic Creation
The database is created automatically when the API starts via:
- `context.Database.EnsureCreated()` in `Program.cs` (line 141)
- Seed data is automatically populated with 100+ patients, 50+ doctors, 300+ appointments, etc.

## 🚀 How to Create the Database

Simply run the API:

```bash
cd src/Healthcare.API
dotnet run
```

The database will be created automatically on first run with all tables and seed data.

## 📊 Database Schema

The database includes tables for all bounded contexts:
- **IdentityContext**: Users, Roles, Permissions, UserRoles
- **PatientContext**: Patients, MedicalHistories, Allergies, Medications
- **ClinicianContext**: Doctors, Nurses, Specializations, Schedules
- **AppointmentsContext**: Appointments
- **BillingContext**: Invoices, Payments, InvoiceLineItems
- **LabContext**: LabOrders, LabTests
- **NotificationsContext**: Notifications

## 🔍 Verify Database Creation

After running the API, check for the database file:
```powershell
Test-Path "src\Healthcare.API\healthcare.db"
```

Or view it:
```powershell
Get-Item "src\Healthcare.API\healthcare.db" | Format-List Name, Length, LastWriteTime
```

## 📝 Notes

- The database uses SQLite (file-based, no server required)
- All EF Core configurations are in place
- Value objects (Insurance, LabResult, Address, etc.) are configured as owned entities
- Seed data includes realistic test data for all contexts

