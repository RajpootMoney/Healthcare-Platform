# Architecture Documentation

## Clean Architecture Overview

This Healthcare Management System follows **Clean Architecture** principles, ensuring:

1. **Independence of Frameworks**: Business logic doesn't depend on frameworks
2. **Testability**: Business logic can be tested without UI, database, or external services
3. **Independence of UI**: UI can be changed without affecting business logic
4. **Independence of Database**: Business logic is independent of database
5. **Independence of External Services**: Business logic doesn't depend on external services

## Layer Dependencies

```
┌─────────────────────────────────────────┐
│           API Layer                      │  ← Controllers, Middleware
│  (Healthcare.API)                        │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│      Application Layer                   │  ← Use Cases, CQRS, DTOs
│  (Healthcare.Application)                │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│         Domain Layer                     │  ← Entities, Value Objects, Aggregates
│  (Healthcare.Domain)                      │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│      Infrastructure Layer                │  ← EF Core, Repositories, External Services
│  (Healthcare.Infrastructure)              │
└──────────────────────────────────────────┘
```

### Dependency Rule

**Dependencies point inward**: Outer layers depend on inner layers, but inner layers never depend on outer layers.

- API depends on Application
- Application depends on Domain
- Infrastructure depends on Domain
- Domain depends on nothing

## Layer Responsibilities

### Domain Layer

**Purpose**: Contains enterprise-wide business rules and entities.

**Contains**:
- Entities (with identity)
- Value Objects (immutable, no identity)
- Aggregate Roots (consistency boundaries)
- Domain Events
- Repository Interfaces
- Domain Services

**Rules**:
- No dependencies on other layers
- Pure business logic
- No framework dependencies

**Example**:
```csharp
// Domain entity - no dependencies
public class Patient : AggregateRoot
{
    public string FirstName { get; private set; }
    // Business logic methods
}
```

### Application Layer

**Purpose**: Contains application-specific business rules and use cases.

**Contains**:
- Commands (CQRS)
- Queries (CQRS)
- Command/Query Handlers
- DTOs
- Validators (FluentValidation)
- Mappings (AutoMapper)

**Rules**:
- Depends only on Domain
- No framework dependencies (except MediatR, FluentValidation)
- Orchestrates domain objects

**Example**:
```csharp
// Application command
public class RegisterCommand : IRequest<Result<Guid>>
{
    public string Email { get; set; }
    // ...
}

// Application handler
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<Guid>>
{
    // Orchestrates domain objects
}
```

### Infrastructure Layer

**Purpose**: Implements interfaces defined in Domain and Application layers.

**Contains**:
- EF Core DbContext
- Repository Implementations
- External Service Implementations
- Unit of Work
- Caching
- Logging

**Rules**:
- Implements abstractions
- Handles technical concerns
- Can depend on frameworks

**Example**:
```csharp
// Infrastructure repository implementation
public class PatientRepository : BaseRepository<Patient>, IPatientRepository
{
    // EF Core implementation
}
```

### API Layer

**Purpose**: Entry point for the application, handles HTTP requests.

**Contains**:
- Controllers
- Middleware
- Configuration
- Startup/Program

**Rules**:
- Thin layer, delegates to Application
- No business logic
- Handles HTTP concerns only

**Example**:
```csharp
// API controller - thin layer
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;
    
    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(Guid id)
    {
        var query = new GetPatientByIdQuery { Id = id };
        return await _mediator.Send(query);
    }
}
```

## CQRS Pattern

**Command Query Responsibility Segregation** separates read and write operations:

### Commands (Write Operations)
- Modify system state
- Return success/failure
- Example: `RegisterCommand`, `CreateAppointmentCommand`

### Queries (Read Operations)
- Read data only
- No side effects
- Example: `GetPatientByIdQuery`, `GetAppointmentsQuery`

### Benefits
- Clear separation of concerns
- Independent scaling
- Optimized read/write models
- Better performance

## Repository Pattern

**Purpose**: Abstracts data access logic.

### Interface (Domain Layer)
```csharp
public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetByUserIdAsync(Guid userId);
}
```

### Implementation (Infrastructure Layer)
```csharp
public class PatientRepository : BaseRepository<Patient>, IPatientRepository
{
    // EF Core implementation
}
```

### Benefits
- Testability (can mock repositories)
- Flexibility (can change data access)
- Clean separation

## Unit of Work Pattern

**Purpose**: Ensures transactional consistency across multiple repositories.

```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
}
```

## Domain Events

**Purpose**: Decouple aggregates and trigger side effects.

### Example Flow
1. Appointment is created
2. `AppointmentCreatedEvent` is raised
3. Event handler sends notification
4. Aggregates remain decoupled

## SOLID Principles in Architecture

### Single Responsibility
- Each layer has one responsibility
- Each class has one reason to change

### Open/Closed
- Behaviors extended via pipeline behaviors
- New features added without modifying existing code

### Liskov Substitution
- Repository implementations are interchangeable
- Can swap implementations without breaking code

### Interface Segregation
- Specific interfaces per aggregate
- Clients depend only on what they need

### Dependency Inversion
- High-level modules depend on abstractions
- Dependency injection throughout

## Request Flow

```
HTTP Request
    ↓
Controller (API Layer)
    ↓
MediatR (Application Layer)
    ↓
Validation Behavior
    ↓
Command/Query Handler (Application Layer)
    ↓
Repository (Infrastructure Layer)
    ↓
Database (SQLite)
    ↓
Response flows back up
```

## Error Handling

1. **Domain Layer**: Throws domain exceptions
2. **Application Layer**: Returns `Result<T>` pattern
3. **API Layer**: Middleware catches exceptions
4. **Response**: Consistent error format

## Logging

- **Serilog** for structured logging
- Logs at each layer
- Correlation IDs for request tracking
- File and console sinks

## Security

- **JWT Authentication**: Token-based auth
- **RBAC**: Role-based access control
- **Password Hashing**: ASP.NET Identity
- **Input Validation**: FluentValidation
- **HTTPS**: Enforced in production

## Performance Considerations

- **Async/Await**: All I/O operations are async
- **Caching**: Infrastructure ready for caching
- **Pagination**: For large datasets
- **Filtering**: At repository level

## Testing Strategy

- **Unit Tests**: Domain logic
- **Integration Tests**: Repositories, API
- **Test Data Builders**: For test data creation

## Deployment Considerations

- **Database Migrations**: EF Core migrations
- **Configuration**: appsettings.json
- **Environment Variables**: For secrets
- **Docker**: Ready for containerization

---

This architecture ensures maintainability, testability, and scalability.

