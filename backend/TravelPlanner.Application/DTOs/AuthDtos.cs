using System.ComponentModel.DataAnnotations;

namespace TravelPlanner.Application.DTOs;

public class RegisterRequest
{
    [Required]
    public string FullName { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    [Required, MinLength(6)]
    public string Password { get; set; }
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}

public class UserResponse
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
}

public class AuthResponse
{
    // Used internally by AuthService to pass the token back to the controller
    // so the controller can set it in an HttpOnly cookie.
    public string Token { get; set; }
    public UserResponse User { get; set; }
}
