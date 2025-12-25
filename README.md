# Healthcare Management System

A complete enterprise-grade Healthcare Management System built with .NET 8 Web API (Backend), React (Frontend), SQLite (Database), following Clean Architecture, Domain-Driven Design (DDD), and SOLID principles.

## 🏗️ Architecture Overview

This application follows **Clean Architecture** with clear separation of concerns across multiple layers:

### Layers

1. **Domain Layer** (`Healthcare.Domain`)
   - Core business logic
   - Entities, Value Objects, Aggregate Roots
   - Domain Events
   - Repository interfaces
   - No dependencies on other layers

2. **Application Layer** (`Healthcare.Application`)
   - Use cases (CQRS with MediatR)
   - DTOs, Mappings (AutoMapper)
   - Validators (FluentValidation)
   - Depends only on Domain

3. **Infrastructure Layer** (`Healthcare.Infrastructure`)
   - Data access (EF Core)
   - Repository implementations
   - External services
   - Depends on Domain and Application

4. **API Layer** (`Healthcare.API`)
   - Controllers
   - Middleware
   - Configuration
   - Depends on Application and Infrastructure

5. **Frontend** (`frontend/`)
   - React with TypeScript
   - Vite build tool
   - React Router for navigation
   - Context API for state management

## 🎯 Domain-Driven Design (DDD)

### Bounded Contexts

The system is organized into **7 Bounded Contexts**, each representing a distinct domain:

#### 1. **IdentityContext**
- **Purpose**: User authentication and authorization
- **Aggregate Roots**: `User`
- **Entities**: `Role`, `Permission`, `UserRole`
- **Value Objects**: `Email`
- **Features**: JWT authentication, RBAC, password hashing, refresh tokens

#### 2. **PatientContext**
- **Purpose**: Patient information management
- **Aggregate Roots**: `Patient`
- **Entities**: `MedicalHistory`, `Allergy`, `Medication`
- **Value Objects**: `PhoneNumber`, `Address`, `EmergencyContact`, `Gender`
- **Features**: Patient CRUD, medical history tracking, allergies, medications

#### 3. **ClinicianContext**
- **Purpose**: Healthcare provider management
- **Aggregate Roots**: `Doctor`, `Nurse`
- **Entities**: `Specialization`, `Schedule`
- **Features**: Doctor/Nurse management, specializations, schedules

#### 4. **AppointmentsContext**
- **Purpose**: Appointment scheduling
- **Aggregate Roots**: `Appointment`
- **Value Objects**: `TimeSlot`, `AppointmentStatus`
- **Domain Events**: `AppointmentCreatedEvent`, `AppointmentCancelledEvent`
- **Features**: Appointment booking, cancellation, rescheduling, status management

#### 5. **BillingContext**
- **Purpose**: Financial management
- **Aggregate Roots**: `Invoice`
- **Entities**: `Payment`, `InvoiceLineItem`
- **Value Objects**: `Insurance`, `InvoiceStatus`, `PaymentMethod`
- **Features**: Invoice generation, payment processing, insurance handling

#### 6. **LabContext**
- **Purpose**: Laboratory test management
- **Aggregate Roots**: `LabOrder`
- **Entities**: `LabTest`
- **Value Objects**: `LabResult`, `LabOrderStatus`, `LabTestStatus`
- **Features**: Lab order creation, test tracking, result recording

#### 7. **NotificationsContext**
- **Purpose**: Notification system
- **Aggregate Roots**: `Notification`
- **Value Objects**: `NotificationType`, `NotificationChannel`
- **Features**: Email, SMS, internal notifications, domain event integration

## 🔧 SOLID Principles

### Single Responsibility Principle (SRP)
- Each class has one reason to change
- Controllers handle HTTP requests only
- Repositories handle data access only
- Services handle business logic only

### Open/Closed Principle (OCP)
- Behaviors can be extended without modification
- MediatR pipeline behaviors
- Repository pattern allows different implementations

### Liskov Substitution Principle (LSP)
- Derived classes can replace base classes
- Repository implementations are interchangeable

### Interface Segregation Principle (ISP)
- Clients depend only on interfaces they use
- Specific repository interfaces per aggregate

### Dependency Inversion Principle (DIP)
- High-level modules don't depend on low-level modules
- Both depend on abstractions
- Dependency injection throughout

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- SQLite (included with .NET)

### Backend Setup

1. Navigate to the solution directory:
```bash
cd src
```

2. Restore packages:
```bash
dotnet restore
```

3. Run the API:
```bash
cd Healthcare.API
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

### Frontend Setup

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
npm run dev
```

The frontend will be available at `http://localhost:5173`

## 📊 Database

The system uses **SQLite** for data persistence. The database is automatically created on first run and seeded with:

- **100+ Patients** with medical histories, allergies, and medications
- **50+ Doctors** with specializations and schedules
- **300+ Appointments** with various statuses
- **200+ Lab Tests** with results
- **200+ Invoices** with payments
- **10+ Admin Users**
- **20+ Nurses**
- **10+ Lab Technicians**

### Seed Data Credentials

- **Admin**: `admin1@healthcare.com` / `Admin123!`
- **Doctor**: `doctor1@healthcare.com` / `Doctor123!`
- **Patient**: `patient1@healthcare.com` / `Patient123!`
- **Nurse**: `nurse1@healthcare.com` / `Nurse123!`
- **Lab Tech**: `labtech1@healthcare.com` / `LabTech123!`

## 🔐 Authentication & Authorization

### JWT Authentication
- JWT tokens with 1-hour expiration
- Refresh token mechanism
- Secure password hashing using ASP.NET Identity

### Role-Based Access Control (RBAC)
- **Admin**: Full system access
- **Doctor**: Patient management, appointments, lab orders
- **Patient**: View own records, book appointments
- **Nurse**: Patient care, appointment assistance
- **LabTechnician**: Lab order processing, result entry

## 📡 API Endpoints

### Identity
- `POST /api/identity/register` - Register new user
- `POST /api/identity/login` - Authenticate user

### Patients
- `GET /api/patients/{id}` - Get patient by ID

### Swagger Documentation
Access Swagger UI at `https://localhost:5001/swagger` when running the API

## 🧪 Testing

### Unit Tests
```bash
cd tests/Healthcare.Tests
dotnet test
```

### Integration Tests
Integration tests are included for repository implementations and API endpoints.

## 📁 Project Structure

```
Healthcare/
├── src/
│   ├── Healthcare.Domain/          # Domain layer (entities, value objects, aggregates)
│   ├── Healthcare.Application/     # Application layer (CQRS, DTOs, validators)
│   ├── Healthcare.Infrastructure/  # Infrastructure layer (EF Core, repositories)
│   └── Healthcare.API/            # API layer (controllers, middleware)
├── frontend/                       # React frontend
├── tests/                          # Test projects
└── README.md
```

## 🎨 Frontend Architecture

### Folder Structure
```
frontend/src/
├── api/              # API service layer
├── components/       # Reusable UI components
├── pages/            # Page components (routes)
├── hooks/            # Custom React hooks
├── context/          # React Context providers
├── services/         # Business logic services
└── utils/            # Utility functions
```

### Key Features
- **JWT Storage**: Secure token storage in localStorage
- **React Router**: Client-side routing
- **Context API**: Global state management
- **Axios Interceptors**: Automatic token injection
- **Role-Based UI**: Conditional rendering based on user role
- **Form Validation**: React Hook Form + Yup

## 🔄 CQRS Pattern

The application uses **Command Query Responsibility Segregation (CQRS)**:

- **Commands**: Modify state (Create, Update, Delete)
- **Queries**: Read data (Get, List, Search)
- **MediatR**: Mediator pattern for request handling
- **Handlers**: Separate handlers for each command/query

## 📝 Domain Events

Domain events are raised when important business logic occurs:

- `AppointmentCreatedEvent` - When appointment is created
- `AppointmentCancelledEvent` - When appointment is cancelled

Events trigger side effects like notifications without coupling aggregates.

## 🛠️ Enterprise Features

### Security
- ✅ JWT Authentication
- ✅ Role-Based Authorization
- ✅ Password Hashing
- ✅ Refresh Token Mechanism
- ✅ Input Validation
- ✅ Audit Logging (via CreatedAt/UpdatedAt)

### Architecture
- ✅ CQRS Pattern
- ✅ MediatR for Request Handling
- ✅ Domain Events
- ✅ Repository + Unit of Work
- ✅ FluentValidation
- ✅ Result<T> Pattern
- ✅ Error Handling Middleware
- ✅ Structured Logging (Serilog)

### Performance
- ✅ Async/Await Everywhere
- ✅ Pagination Support
- ✅ Filtering & Sorting
- ✅ Caching Layer (Infrastructure ready)

## 📚 Documentation

- **Architecture**: See `ARCHITECTURE.md` for detailed architecture explanation
- **DDD**: See `DDD.md` for Domain-Driven Design patterns
- **API**: Swagger documentation available at `/swagger`

## 🤝 Contributing

This is an enterprise-grade reference implementation. When extending:

1. Follow Clean Architecture principles
2. Maintain DDD boundaries
3. Apply SOLID principles
4. Add comprehensive comments
5. Write unit tests
6. Update documentation

## 📄 License

This project is a demonstration of enterprise software architecture patterns.

## 🎓 Learning Resources

- **Clean Architecture**: Robert C. Martin
- **Domain-Driven Design**: Eric Evans
- **SOLID Principles**: Robert C. Martin
- **CQRS**: Greg Young

---

**Built with ❤️ using Clean Architecture, DDD, and SOLID principles**

