namespace ims_dot_net.DTOs.Auth;

public class LoginResponseDto
{
    public long Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public long ExpiresIn { get; set; } = 86400000;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}
