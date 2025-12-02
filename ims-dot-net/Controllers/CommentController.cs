using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ims_dot_net.Services;
using ims_dot_net.DTOs.Comment;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Controllers;

[ApiController]
[Authorize]
public class CommentController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost("api/posts/{postId}/comments")]
    public async Task<IActionResult> CreateComment(long postId, [FromBody] CreateCommentDto dto)
    {
        try
        {
            var userId = GetUserId();
            var comment = await _commentService.CreateCommentAsync(postId, dto, userId);
            var response = new ApiResponse<object>
            {
                Status = "CREATED",
                Message = "Comment created successfully",
                Data = comment
            };
            return StatusCode(201, response);
        }
        catch (KeyNotFoundException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "NOT_FOUND",
                Message = ex.Message
            };
            return NotFound(response);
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

    [HttpGet("api/posts/{postId}/comments")]
    public async Task<IActionResult> GetCommentsByPost(long postId, [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        try
        {
            var (comments, pagination) = await _commentService.GetCommentsByPostAsync(postId, page, size);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Comments retrieved successfully",
                Data = comments,
                Pagination = pagination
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

    [HttpGet("api/comments/{id}")]
    public async Task<IActionResult> GetCommentById(long id)
    {
        try
        {
            var comment = await _commentService.GetCommentByIdAsync(id);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Comment retrieved successfully",
                Data = comment
            };
            return Ok(response);
        }
        catch (KeyNotFoundException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "NOT_FOUND",
                Message = ex.Message
            };
            return NotFound(response);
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

    [HttpPut("api/comments/{id}")]
    public async Task<IActionResult> UpdateComment(long id, [FromBody] UpdateCommentDto dto)
    {
        try
        {
            var userId = GetUserId();
            var isAdmin = IsAdmin();
            var comment = await _commentService.UpdateCommentAsync(id, dto, userId, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Comment updated successfully",
                Data = comment
            };
            return Ok(response);
        }
        catch (KeyNotFoundException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "NOT_FOUND",
                Message = ex.Message
            };
            return NotFound(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "FORBIDDEN",
                Message = ex.Message
            };
            return StatusCode(403, response);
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

    [HttpDelete("api/comments/{id}")]
    public async Task<IActionResult> DeleteComment(long id)
    {
        try
        {
            var userId = GetUserId();
            var isAdmin = IsAdmin();
            await _commentService.DeleteCommentAsync(id, userId, isAdmin);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "NOT_FOUND",
                Message = ex.Message
            };
            return NotFound(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            var response = new ApiResponse<object>
            {
                Status = "FORBIDDEN",
                Message = ex.Message
            };
            return StatusCode(403, response);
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

    private bool IsAdmin()
    {
        return User.IsInRole("ADMIN");
    }
}
