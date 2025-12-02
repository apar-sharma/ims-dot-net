using Microsoft.AspNetCore.Mvc;
using ims_dot_net.Services;
using ims_dot_net.DTOs.Auth;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
            var user = await _authService.RegisterAsync(request);
            var response = new ApiResponse<object>
            {
                Status = "CREATED",
                Message = "User registered successfully",
                Data = user
            };
            return StatusCode(201, response);
        }
        catch (InvalidOperationException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "BAD_REQUEST",
                Message = ex.Message
            };
            return BadRequest(response);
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

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            var loginResponse = await _authService.LoginAsync(request);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Login successful",
                Data = loginResponse
            };
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "UNAUTHORIZED",
                Message = ex.Message
            };
            return Unauthorized(response);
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
