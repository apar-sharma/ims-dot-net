using System.ComponentModel.DataAnnotations;

namespace ims_dot_net.DTOs.Auth;

public class RegisterRequestDto
{
    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    [Required]
    [EmailAddress]
    [RegularExpression(@".+@infinite\.com$", ErrorMessage = "Email must be a valid Infinite email address")]
    public string Email { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public double PhoneNumber { get; set; }

    public List<RoleDto>? Roles { get; set; }
}

public class RoleDto
{
    public string RoleName { get; set; } = "USER";
}
