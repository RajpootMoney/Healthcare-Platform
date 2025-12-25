using MediatR;
using Healthcare.Application.Common.Models;
using Healthcare.Application.Patients.DTOs;
using Healthcare.Domain.PatientContext.Repositories;
using AutoMapper;

namespace Healthcare.Application.Patients.Queries.GetPatientById;

/// <summary>
/// Handler for GetPatientByIdQuery.
/// 
/// CQRS Pattern: Query Handler
/// SOLID: Single Responsibility, Dependency Inversion
/// </summary>
public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, Result<PatientDto>>
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public GetPatientByIdQueryHandler(IPatientRepository patientRepository, IMapper mapper)
    {
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<Result<PatientDto>> Handle(GetPatientByIdQuery request, CancellationToken cancellationToken)
    {
        var patient = await _patientRepository.GetByIdAsync(request.Id, cancellationToken);

        if (patient == null)
        {
            return Result.Failure<PatientDto>("Patient not found");
        }

        var dto = _mapper.Map<PatientDto>(patient);
        return Result.Success(dto);
    }
}

