using Microsoft.EntityFrameworkCore;
using ims_dot_net.Data;
using ims_dot_net.DTOs.User;

namespace ims_dot_net.Services;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllUsersAsync();
}

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .Include(u => u.Roles)
            .ToListAsync();

        return users.Select(u => new UserResponseDto
        {
            Id = u.Id,
            Username = u.Username,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            Roles = u.Roles.Select(r => new RoleResponseDto
            {
                Id = r.Id,
                RoleName = r.RoleName
            }).ToList()
        }).ToList();
    }
}
