using MediatR;
using Healthcare.Application.Common.Models;
using Healthcare.Domain.IdentityContext.Entities;
using Healthcare.Domain.IdentityContext.Repositories;
using Healthcare.Domain.IdentityContext.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Healthcare.Application.Identity.Commands.Register;

/// <summary>
/// Handler for RegisterCommand.
/// 
/// CQRS Pattern: Command Handler
/// - Handles the command and performs the business operation
/// 
/// SOLID Principles:
/// - Single Responsibility: Handles user registration
/// - Dependency Inversion: Depends on repository abstraction
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if email already exists
        var email = Email.Create(request.Email);
        if (await _userRepository.EmailExistsAsync(email, cancellationToken))
        {
            return Result.Failure<Guid>("Email is already registered");
        }

        // Hash password
        var user = User.Create(email, string.Empty, request.FullName, request.Role);
        var hashedPassword = _passwordHasher.HashPassword(user, request.Password);
        user.UpdatePassword(hashedPassword);

        // Save user
        await _userRepository.AddAsync(user, cancellationToken);

        return Result.Success(user.Id);
    }
}

