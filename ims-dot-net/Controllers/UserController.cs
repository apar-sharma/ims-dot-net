using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ims_dot_net.Services;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> GetAllUsers()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Users retrieved successfully",
                Data = users
            };
            return Ok(response);
        }
        catch (Exception ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "INTERNAL_SERVER_ERROR",
                Message = ex.Message
            };
            return StatusCode(500, response);
        }
    }
}
