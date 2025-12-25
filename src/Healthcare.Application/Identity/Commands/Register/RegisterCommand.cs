using MediatR;
using Healthcare.Application.Common.Models;

namespace Healthcare.Application.Identity.Commands.Register;

/// <summary>
/// Command to register a new user.
/// 
/// CQRS Pattern: Command
/// - Represents an intent to change system state
/// - Does not return data, only success/failure
/// 
/// SOLID Principles:
/// - Single Responsibility: Represents user registration intent
/// </summary>
public class RegisterCommand : IRequest<Result<Guid>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

