using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ims_dot_net.Services;
using ims_dot_net.Models.Enums;
using ims_dot_net.DTOs.Post;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Controllers;

[ApiController]
[Route("api/posts")]
[Authorize]
public class PostController : ControllerBase
{
    private readonly IPostService _postService;

    public PostController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostDto dto)
    {
        try
        {
            var userId = GetUserId();
            var post = await _postService.CreatePostAsync(dto, userId);
            var response = new ApiResponse<object>
            {
                Status = "CREATED",
                Message = "Post created successfully",
                Data = post
            };
            return StatusCode(201, response);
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

    [HttpGet]
    public async Task<IActionResult> GetAllPosts([FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        try
        {
            var isAdmin = IsAdmin();
            var (posts, pagination) = await _postService.GetAllPostsAsync(page, size, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Posts fetched successfully",
                Data = posts,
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

    [HttpGet("tag/{tag}")]
    public async Task<IActionResult> GetPostsByTag(PostTag tag, [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        try
        {
            var isAdmin = IsAdmin();
            var (posts, pagination) = await _postService.GetPostsByTagAsync(tag, page, size, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Posts fetched successfully by tag",
                Data = posts,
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

    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetPostsByStatus(PostStatus status, [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        try
        {
            var isAdmin = IsAdmin();
            var (posts, pagination) = await _postService.GetPostsByStatusAsync(status, page, size, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Posts fetched successfully by status",
                Data = posts,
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

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetPostsByUser(long userId, [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        try
        {
            var isAdmin = IsAdmin();
            var (posts, pagination) = await _postService.GetPostsByUserAsync(userId, page, size, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Posts fetched successfully by user",
                Data = posts,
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

    [HttpGet("user/{userId}/status/{status}")]
    public async Task<IActionResult> GetUserPostsByStatus(long userId, PostStatus status, [FromQuery] int page = 0, [FromQuery] int size = 10)
    {
        try
        {
            var requestingUserId = GetUserId();
            var isAdmin = IsAdmin();
            var (posts, pagination) = await _postService.GetUserPostsByStatusAsync(userId, status, page, size, requestingUserId, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Posts fetched successfully",
                Data = posts,
                Pagination = pagination
            };
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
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

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPostById(long id)
    {
        try
        {
            var post = await _postService.GetPostByIdAsync(id);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Post fetched successfully",
                Data = post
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

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePost(long id, [FromBody] UpdatePostDto dto)
    {
        try
        {
            var userId = GetUserId();
            var isAdmin = IsAdmin();
            var post = await _postService.UpdatePostAsync(id, dto, userId, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Post updated successfully",
                Data = post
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

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> UpdatePostStatus(long id, [FromBody] UpdatePostStatusDto dto)
    {
        try
        {
            var post = await _postService.UpdatePostStatusAsync(id, dto);
            var response = new ApiResponse<object>
            {
                Status = "OK",
                Message = "Post status updated successfully",
                Data = post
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(long id)
    {
        try
        {
            var userId = GetUserId();
            var isAdmin = IsAdmin();
            await _postService.DeletePostAsync(id, userId, isAdmin);
            var response = new ApiResponse<object>
            {
                Status = "NO_CONTENT",
                Message = "Post deleted successfully"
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
