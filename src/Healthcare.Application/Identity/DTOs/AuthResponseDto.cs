namespace Healthcare.Application.Identity.DTOs;

/// <summary>
/// DTO for authentication response.
/// 
/// DDD Pattern: DTO (Data Transfer Object)
/// - Used to transfer data across layer boundaries
/// - Prevents exposing domain entities directly
/// 
/// SOLID Principles:
/// - Single Responsibility: Represents authentication response data
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = null!;
}

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

