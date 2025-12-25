using Microsoft.AspNetCore.Mvc;
using MediatR;
using Healthcare.Application.Patients.Queries.GetPatientById;
using Healthcare.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;

namespace Healthcare.API.Controllers;

/// <summary>
/// Patients controller.
/// 
/// Clean Architecture: Presentation Layer
/// CQRS: Uses queries for read operations
/// 
/// SOLID Principles:
/// - Single Responsibility: Handles HTTP requests for patient operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PatientsController> _logger;

    public PatientsController(IMediator mediator, ILogger<PatientsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get a patient by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Result<Application.Patients.DTOs.PatientDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result<Application.Patients.DTOs.PatientDto>>> GetById(Guid id)
    {
        var query = new GetPatientByIdQuery { Id = id };
        var result = await _mediator.Send(query);

        if (result.IsFailure)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}

