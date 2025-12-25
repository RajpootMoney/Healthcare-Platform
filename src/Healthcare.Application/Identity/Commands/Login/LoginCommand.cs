using MediatR;
using Healthcare.Application.Common.Models;
using Healthcare.Application.Identity.DTOs;

namespace Healthcare.Application.Identity.Commands.Login;

/// <summary>
/// Command to authenticate a user.
/// 
/// CQRS Pattern: Command
/// </summary>
public class LoginCommand : IRequest<Result<AuthResponseDto>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

