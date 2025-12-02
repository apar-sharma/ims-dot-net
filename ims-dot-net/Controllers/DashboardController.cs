using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ims_dot_net.Services;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("user/summary")]
    public async Task<IActionResult> GetUserDashboard()
    {
        try
        {
            var userId = GetUserId();
            var dashboard = await _dashboardService.GetUserDashboardAsync(userId);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "User dashboard summary retrieved successfully",
                Data = dashboard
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

    [HttpGet("admin/summary")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> GetAdminDashboard()
    {
        try
        {
            var dashboard = await _dashboardService.GetAdminDashboardAsync();
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Admin dashboard summary retrieved successfully",
                Data = dashboard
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

    private long GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return long.Parse(userIdClaim ?? "0");
    }
}
