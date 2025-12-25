using MediatR;
using Healthcare.Application.Common.Models;
using Healthcare.Application.Patients.DTOs;

namespace Healthcare.Application.Patients.Queries.GetPatientById;

/// <summary>
/// Query to get a patient by ID.
/// 
/// CQRS Pattern: Query
/// - Represents a read operation
/// - Does not modify system state
/// 
/// SOLID Principles:
/// - Single Responsibility: Represents patient retrieval intent
/// </summary>
public class GetPatientByIdQuery : IRequest<Result<PatientDto>>
{
    public Guid Id { get; set; }
}

