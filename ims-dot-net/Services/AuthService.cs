using Microsoft.EntityFrameworkCore;
using ims_dot_net.Data;
using ims_dot_net.Models;
using ims_dot_net.DTOs.Auth;
using ims_dot_net.DTOs.User;
using BCrypt.Net;

namespace ims_dot_net.Services;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterRequestDto request);
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
}

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthService(ApplicationDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            throw new InvalidOperationException("Username already exists");

        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            throw new InvalidOperationException("Email already exists");

        var user = new User
        {
            Username = request.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        if (request.Roles != null && request.Roles.Any())
        {
            foreach (var roleDto in request.Roles)
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleDto.RoleName);
                if (role == null)
                {
                    role = new Role { RoleName = roleDto.RoleName };
                    _context.Roles.Add(role);
                    await _context.SaveChangesAsync();
                }
                user.Roles.Add(role);
            }
        }
        else
        {
            var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "USER");
            if (userRole == null)
            {
                userRole = new Role { RoleName = "USER" };
                _context.Roles.Add(userRole);
                await _context.SaveChangesAsync();
            }
            user.Roles.Add(userRole);
        }

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Roles = user.Roles.Select(r => new RoleResponseDto
            {
                Id = r.Id,
                RoleName = r.RoleName
            }).ToList()
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _context.Users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            throw new UnauthorizedAccessException("Invalid username or password");

        var token = _tokenService.GenerateToken(user);

        return new LoginResponseDto
        {
            Id = user.Id,
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Roles = user.Roles.Select(r => r.RoleName).ToList()
        };
    }
}
