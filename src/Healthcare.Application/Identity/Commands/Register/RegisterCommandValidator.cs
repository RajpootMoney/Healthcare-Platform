using FluentValidation;

namespace Healthcare.Application.Identity.Commands.Register;

/// <summary>
/// Validator for RegisterCommand.
/// 
/// SOLID Principles:
/// - Single Responsibility: Validates registration command
/// 
/// FluentValidation provides declarative validation rules.
/// </summary>
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one number");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required")
            .MaximumLength(200).WithMessage("Full name must not exceed 200 characters");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required")
            .Must(BeValidRole).WithMessage("Invalid role");
    }

    private bool BeValidRole(string role)
    {
        var validRoles = new[] { "Admin", "Doctor", "Patient", "Nurse", "LabTechnician" };
        return validRoles.Contains(role);
    }
}

