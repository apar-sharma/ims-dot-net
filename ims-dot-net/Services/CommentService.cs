using Microsoft.EntityFrameworkCore;
using ims_dot_net.Data;
using ims_dot_net.Models;
using ims_dot_net.DTOs.Comment;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Services;

public interface ICommentService
{
    Task<CommentResponseDto> CreateCommentAsync(long postId, CreateCommentDto dto, long userId);
    Task<(List<CommentResponseDto>, PaginationMetadata)> GetCommentsByPostAsync(long postId, int page, int size);
    Task<CommentResponseDto> GetCommentByIdAsync(long id);
    Task<CommentResponseDto> UpdateCommentAsync(long id, UpdateCommentDto dto, long userId, bool isAdmin);
    Task DeleteCommentAsync(long id, long userId, bool isAdmin);
}

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _context;

    public CommentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CommentResponseDto> CreateCommentAsync(long postId, CreateCommentDto dto, long userId)
    {
        var post = await _context.Posts.FindAsync(postId);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        var comment = new Comment
        {
            Content = dto.Content,
            PostId = postId,
            CreatedById = userId
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return await GetCommentResponseDto(comment.Id);
    }

    public async Task<(List<CommentResponseDto>, PaginationMetadata)> GetCommentsByPostAsync(long postId, int page, int size)
    {
        var query = _context.Comments.Where(c => c.PostId == postId);
        
        var totalElements = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalElements / (double)size);

        var comments = await query
            .Include(c => c.CreatedBy)
            .OrderBy(c => c.CreatedAt)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        var commentDtos = comments.Select(c => new CommentResponseDto
        {
            Id = c.Id,
            Content = c.Content,
            PostId = c.PostId,
            CreatedById = c.CreatedById,
            CreatedByUsername = c.CreatedBy.Username,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        }).ToList();

        var pagination = new PaginationMetadata
        {
            PageNumber = page,
            PageSize = size,
            TotalElements = totalElements,
            TotalPages = totalPages,
            Last = page >= totalPages - 1
        };

        return (commentDtos, pagination);
    }

    public async Task<CommentResponseDto> GetCommentByIdAsync(long id)
    {
        return await GetCommentResponseDto(id);
    }

    public async Task<CommentResponseDto> UpdateCommentAsync(long id, UpdateCommentDto dto, long userId, bool isAdmin)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            throw new KeyNotFoundException("Comment not found");

        if (!isAdmin && comment.CreatedById != userId)
            throw new UnauthorizedAccessException("You can only update your own comments");

        comment.Content = dto.Content;
        comment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetCommentResponseDto(id);
    }

    public async Task DeleteCommentAsync(long id, long userId, bool isAdmin)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null)
            throw new KeyNotFoundException("Comment not found");

        if (!isAdmin && comment.CreatedById != userId)
            throw new UnauthorizedAccessException("You can only delete your own comments");

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
    }

    private async Task<CommentResponseDto> GetCommentResponseDto(long id)
    {
        var comment = await _context.Comments
            .Include(c => c.CreatedBy)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comment == null)
            throw new KeyNotFoundException("Comment not found");

        return new CommentResponseDto
        {
            Id = comment.Id,
            Content = comment.Content,
            PostId = comment.PostId,
            CreatedById = comment.CreatedById,
            CreatedByUsername = comment.CreatedBy.Username,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };
    }
}
