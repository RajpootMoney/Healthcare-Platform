using Microsoft.AspNetCore.Mvc;
using MediatR;
using Healthcare.Application.Identity.Commands.Register;
using Healthcare.Application.Identity.Commands.Login;
using Healthcare.Application.Common.Models;

namespace Healthcare.API.Controllers;

/// <summary>
/// Identity controller for authentication and authorization.
/// 
/// Clean Architecture: Presentation Layer
/// - Controllers are thin, they only delegate to application layer
/// - No business logic in controllers
/// 
/// SOLID Principles:
/// - Single Responsibility: Handles HTTP requests for identity operations
/// - Dependency Inversion: Depends on MediatR abstraction
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class IdentityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<IdentityController> _logger;

    public IdentityController(IMediator mediator, ILogger<IdentityController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<Guid>>> Register([FromBody] RegisterCommand command)
    {
        _logger.LogInformation("Registration attempt for email: {Email}", command.Email);
        
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Authenticate a user and return JWT token.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(Result<Application.Identity.DTOs.AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<Application.Identity.DTOs.AuthResponseDto>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Result<Application.Identity.DTOs.AuthResponseDto>>> Login([FromBody] LoginCommand command)
    {
        _logger.LogInformation("Login attempt for email: {Email}", command.Email);
        
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }
}

