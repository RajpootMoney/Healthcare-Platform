# Domain-Driven Design (DDD) Documentation

## Overview

This Healthcare Management System follows **Domain-Driven Design** principles, organizing the domain into **Bounded Contexts** with clear boundaries and responsibilities.

## Bounded Contexts

### 1. IdentityContext

**Purpose**: Manages user authentication and authorization.

**Aggregate Root**: `User`

**Entities**:
- `Role`: User roles in the system
- `Permission`: Fine-grained permissions
- `UserRole`: Join entity for many-to-many relationship

**Value Objects**:
- `Email`: Email address with validation

**Repository**: `IUserRepository`

**Key Concepts**:
- User is the aggregate root
- Email is a value object (immutable, validated)
- Roles and permissions are entities within the aggregate

### 2. PatientContext

**Purpose**: Manages patient information and medical data.

**Aggregate Root**: `Patient`

**Entities** (within Patient aggregate):
- `MedicalHistory`: Medical history entries
- `Allergy`: Patient allergies
- `Medication`: Current medications

**Value Objects**:
- `PhoneNumber`: Validated phone number
- `Address`: Patient address
- `EmergencyContact`: Emergency contact information
- `Gender`: Gender enumeration

**Repository**: `IPatientRepository`

**Key Concepts**:
- Patient is the aggregate root
- MedicalHistory, Allergy, Medication are part of Patient aggregate
- Consistency boundary: All patient-related data is managed through Patient aggregate

**Business Rules**:
- Patient cannot exist without User
- Medical history entries belong to a patient
- Allergies and medications are tracked per patient

### 3. ClinicianContext

**Purpose**: Manages healthcare providers (doctors, nurses).

**Aggregate Roots**:
- `Doctor`: Doctor aggregate root
- `Nurse`: Nurse aggregate root

**Entities**:
- `Specialization`: Medical specializations
- `Schedule`: Doctor availability schedule

**Repository**: `IDoctorRepository`

**Key Concepts**:
- Doctor and Nurse are separate aggregates
- Specializations are entities
- Schedules belong to Doctor aggregate

### 4. AppointmentsContext

**Purpose**: Manages appointment scheduling.

**Aggregate Root**: `Appointment`

**Value Objects**:
- `TimeSlot`: Appointment time (start, end)
- `AppointmentStatus`: Status enumeration

**Domain Events**:
- `AppointmentCreatedEvent`: Raised when appointment is created
- `AppointmentCancelledEvent`: Raised when appointment is cancelled

**Repository**: `IAppointmentRepository`

**Key Concepts**:
- Appointment is the aggregate root
- TimeSlot is a value object (immutable)
- Domain events decouple from other contexts
- Business rules: Cannot schedule in past, cannot double-book

**Business Rules**:
- Appointment cannot be scheduled in the past
- Cannot cancel completed appointments
- Cannot reschedule cancelled appointments
- TimeSlot ensures end time is after start time

### 5. BillingContext

**Purpose**: Manages financial transactions.

**Aggregate Root**: `Invoice`

**Entities** (within Invoice aggregate):
- `Payment`: Payments applied to invoice
- `InvoiceLineItem`: Invoice line items

**Value Objects**:
- `Insurance`: Insurance information
- `InvoiceStatus`: Invoice status enumeration
- `PaymentMethod`: Payment method enumeration

**Repository**: `IInvoiceRepository`

**Key Concepts**:
- Invoice is the aggregate root
- Payments and line items are part of Invoice aggregate
- Insurance is a value object
- Business rules: Invoice totals calculated automatically

**Business Rules**:
- Invoice totals recalculated when line items change
- Payment status updated automatically
- Overdue invoices marked automatically

### 6. LabContext

**Purpose**: Manages laboratory tests and results.

**Aggregate Root**: `LabOrder`

**Entities** (within LabOrder aggregate):
- `LabTest`: Individual lab tests

**Value Objects**:
- `LabResult`: Test result (value, unit, reference range)
- `LabOrderStatus`: Order status enumeration
- `LabTestStatus`: Test status enumeration

**Repository**: `ILabOrderRepository`

**Key Concepts**:
- LabOrder is the aggregate root
- LabTest is part of LabOrder aggregate
- LabResult is a value object
- Business rules: Order cannot be completed until all tests are completed

**Business Rules**:
- Lab order must have at least one test
- Order cannot be completed until all tests are completed
- Test results must be recorded before completion

### 7. NotificationsContext

**Purpose**: Manages notifications across the system.

**Aggregate Root**: `Notification`

**Value Objects**:
- `NotificationType`: Type of notification
- `NotificationChannel`: Delivery channel (Email, SMS, Internal)

**Repository**: `INotificationRepository`

**Key Concepts**:
- Notification is the aggregate root
- Triggered by domain events from other contexts
- Supports multiple channels

## DDD Patterns Used

### Aggregate Root

**Definition**: Entity that serves as the entry point to an aggregate.

**Examples**:
- `Patient` in PatientContext
- `Appointment` in AppointmentsContext
- `Invoice` in BillingContext

**Rules**:
- Only aggregate roots can be loaded from repositories
- External references only to aggregate roots
- Maintains consistency boundary

### Entity

**Definition**: Object with unique identity.

**Examples**:
- `User`, `Role` in IdentityContext
- `MedicalHistory`, `Allergy` in PatientContext
- `LabTest` in LabContext

**Characteristics**:
- Has an ID
- Mutable
- Compared by identity

### Value Object

**Definition**: Immutable object defined by its attributes.

**Examples**:
- `Email`, `PhoneNumber`, `Address`
- `TimeSlot`, `LabResult`
- `Insurance`

**Characteristics**:
- Immutable
- No identity
- Compared by value
- Validated on creation

### Repository

**Definition**: Abstraction for data access.

**Pattern**:
- Interface in Domain layer
- Implementation in Infrastructure layer
- Only works with aggregate roots

**Examples**:
- `IUserRepository`
- `IPatientRepository`
- `IAppointmentRepository`

### Domain Events

**Definition**: Something important that happened in the domain.

**Purpose**:
- Decouple aggregates
- Trigger side effects
- Enable eventual consistency

**Examples**:
- `AppointmentCreatedEvent`
- `AppointmentCancelledEvent`

**Flow**:
1. Aggregate raises event
2. Event handler processes event
3. Side effects triggered (notifications, etc.)

### Factory

**Definition**: Encapsulates object creation logic.

**Examples**:
- `User.Create()` - Factory method
- `Patient.Create()` - Factory method
- `Email.Create()` - Value object factory

**Benefits**:
- Ensures valid object creation
- Encapsulates creation logic
- Can enforce invariants

### Domain Service

**Definition**: Operation that doesn't naturally belong to an entity.

**Use Cases**:
- Complex business rules spanning aggregates
- Calculations requiring multiple aggregates
- External service integration

## Bounded Context Mapping

```
┌─────────────────┐
│ IdentityContext │  ← User authentication
└────────┬────────┘
         │
         │ UserId reference
         ▼
┌─────────────────┐
│ PatientContext  │  ← Patient management
└────────┬────────┘
         │
         │ PatientId reference
         ▼
┌─────────────────┐
│ Appointments    │  ← Appointment scheduling
│    Context      │
└────────┬────────┘
         │
         │ Domain Events
         ▼
┌─────────────────┐
│ Notifications   │  ← Notification system
│    Context      │
└─────────────────┘
```

## Consistency Boundaries

### Strong Consistency (Within Aggregate)
- Patient and their MedicalHistory
- Invoice and its Payments
- LabOrder and its Tests

### Eventual Consistency (Between Aggregates)
- Appointment creation → Notification
- Invoice generation → Notification
- Lab result ready → Notification

## Ubiquitous Language

**Terms used consistently across the domain**:

- **Patient**: Person receiving healthcare
- **Doctor**: Healthcare provider
- **Appointment**: Scheduled visit
- **Invoice**: Billing document
- **LabOrder**: Laboratory test order
- **Notification**: System message

## Strategic Design

### Bounded Contexts
- Clear boundaries between contexts
- Each context has its own model
- Contexts communicate via events or shared IDs

### Context Mapping
- **Shared Kernel**: Not used (each context is independent)
- **Customer-Supplier**: NotificationsContext consumes events
- **Conformist**: Not applicable
- **Anticorruption Layer**: Not needed (no external systems)

## Tactical Design

### Entities
- Have identity (Guid Id)
- Mutable
- Lifecycle managed

### Value Objects
- Immutable
- Validated on creation
- Compared by value

### Aggregates
- Consistency boundaries
- Transaction boundaries
- Loaded as a unit

### Repositories
- Abstract data access
- Only aggregate roots
- Collection-like interface

### Domain Events
- Represent something that happened
- Immutable
- Timestamped

## Benefits of DDD in This System

1. **Clear Boundaries**: Each context has clear responsibilities
2. **Maintainability**: Changes isolated to contexts
3. **Testability**: Domain logic is pure and testable
4. **Scalability**: Contexts can be split into microservices
5. **Business Alignment**: Code reflects business domain

---

This DDD implementation ensures the codebase accurately represents the healthcare domain and remains maintainable as it grows.

