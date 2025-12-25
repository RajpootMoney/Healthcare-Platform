# Quick Start Guide

## Prerequisites

- .NET 8 SDK installed
- Node.js 18+ and npm installed
- Git (optional)

## Step 1: Clone and Navigate

```bash
cd Healthcare
```

## Step 2: Backend Setup

```bash
# Navigate to API project
cd src/Healthcare.API

# Restore packages
dotnet restore

# Run the API
dotnet run
```

The API will start on:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`
- Swagger: `https://localhost:5001/swagger`

## Step 3: Frontend Setup

Open a new terminal:

```bash
# Navigate to frontend
cd frontend

# Install dependencies
npm install

# Start development server
npm run dev
```

The frontend will start on `http://localhost:5173`

## Step 4: Login

Use these credentials:

- **Admin**: `admin1@healthcare.com` / `Admin123!`
- **Doctor**: `doctor1@healthcare.com` / `Doctor123!`
- **Patient**: `patient1@healthcare.com` / `Patient123!`

## Database

The SQLite database (`healthcare.db`) is automatically created on first run with seed data:
- 100+ Patients
- 50+ Doctors
- 300+ Appointments
- 200+ Lab Tests
- 200+ Invoices

## API Testing

### Using Swagger
1. Navigate to `https://localhost:5001/swagger`
2. Click "Authorize" button
3. Enter JWT token (from login response)
4. Test endpoints

### Using cURL

**Register:**
```bash
curl -X POST https://localhost:5001/api/identity/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "newuser@example.com",
    "password": "Password123!",
    "fullName": "New User",
    "role": "Patient"
  }'
```

**Login:**
```bash
curl -X POST https://localhost:5001/api/identity/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin1@healthcare.com",
    "password": "Admin123!"
  }'
```

**Get Patient (with token):**
```bash
curl -X GET https://localhost:5001/api/patients/{patientId} \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## Project Structure

```
Healthcare/
├── src/
│   ├── Healthcare.Domain/          # Domain entities, value objects
│   ├── Healthcare.Application/     # CQRS, DTOs, validators
│   ├── Healthcare.Infrastructure/  # EF Core, repositories
│   └── Healthcare.API/            # Controllers, middleware
├── frontend/                       # React frontend
├── README.md                       # Main documentation
├── ARCHITECTURE.md                 # Architecture details
└── DDD.md                          # DDD patterns
```

## Troubleshooting

### Backend Issues

**Port already in use:**
```bash
# Change port in appsettings.json or launchSettings.json
```

**Database not created:**
```bash
# Delete healthcare.db and restart
# Database will be recreated with seed data
```

### Frontend Issues

**npm install fails:**
```bash
# Clear cache and retry
npm cache clean --force
npm install
```

**API connection errors:**
- Check backend is running
- Verify CORS settings in Program.cs
- Check proxy configuration in vite.config.ts

## Next Steps

1. Explore the codebase structure
2. Read ARCHITECTURE.md for design patterns
3. Read DDD.md for domain modeling
4. Review API endpoints in Swagger
5. Extend functionality following existing patterns

## Development Tips

- **Backend**: Use Swagger for API testing
- **Frontend**: Use React DevTools for debugging
- **Database**: Use SQLite Browser to view data
- **Logging**: Check `logs/` directory for application logs

## Support

For issues or questions:
1. Check README.md for detailed documentation
2. Review ARCHITECTURE.md for design decisions
3. Examine code comments for implementation details

---

Happy coding! 🚀

