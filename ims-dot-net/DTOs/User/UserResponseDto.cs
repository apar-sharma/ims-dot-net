namespace ims_dot_net.DTOs.User;

public class UserResponseDto
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string Email { get; set; } = string.Empty;
    public double PhoneNumber { get; set; }
    public List<RoleResponseDto> Roles { get; set; } = new();
}

public class RoleResponseDto
{
    public long Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
}
