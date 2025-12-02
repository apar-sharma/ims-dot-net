using Microsoft.EntityFrameworkCore;
using ims_dot_net.Data;
using ims_dot_net.Models;
using ims_dot_net.Models.Enums;
using ims_dot_net.DTOs.Post;
using ims_dot_net.DTOs.Common;

namespace ims_dot_net.Services;

public interface IPostService
{
    Task<PostResponseDto> CreatePostAsync(CreatePostDto dto, long userId);
    Task<(List<PostResponseDto>, PaginationMetadata)> GetAllPostsAsync(int page, int size, bool isAdmin);
    Task<(List<PostResponseDto>, PaginationMetadata)> GetPostsByTagAsync(PostTag tag, int page, int size, bool isAdmin);
    Task<(List<PostResponseDto>, PaginationMetadata)> GetPostsByStatusAsync(PostStatus status, int page, int size, bool isAdmin);
    Task<(List<PostResponseDto>, PaginationMetadata)> GetPostsByUserAsync(long userId, int page, int size, bool isAdmin);
    Task<(List<PostResponseDto>, PaginationMetadata)> GetUserPostsByStatusAsync(long userId, PostStatus status, int page, int size, long requestingUserId, bool isAdmin);
    Task<PostResponseDto> GetPostByIdAsync(long id);
    Task<PostResponseDto> UpdatePostAsync(long id, UpdatePostDto dto, long userId, bool isAdmin);
    Task<PostResponseDto> UpdatePostStatusAsync(long id, UpdatePostStatusDto dto);
    Task DeletePostAsync(long id, long userId, bool isAdmin);
}

public class PostService : IPostService
{
    private readonly ApplicationDbContext _context;

    public PostService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PostResponseDto> CreatePostAsync(CreatePostDto dto, long userId)
    {
        var post = new Post
        {
            Title = dto.Title,
            Content = dto.Content,
            Type = dto.Type,
            Status = PostStatus.PENDING_APPROVAL,
            CreatedById = userId,
            SubmittedAt = DateTime.UtcNow
        };

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return await GetPostResponseDto(post.Id);
    }

    public async Task<(List<PostResponseDto>, PaginationMetadata)> GetAllPostsAsync(int page, int size, bool isAdmin)
    {
        var query = _context.Posts.AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(p => p.Status == PostStatus.APPROVED);
        }

        return await GetPaginatedPosts(query, page, size);
    }

    public async Task<(List<PostResponseDto>, PaginationMetadata)> GetPostsByTagAsync(PostTag tag, int page, int size, bool isAdmin)
    {
        var query = _context.Posts.Where(p => p.Type == tag);

        if (!isAdmin)
        {
            query = query.Where(p => p.Status == PostStatus.APPROVED);
        }

        return await GetPaginatedPosts(query, page, size);
    }

    public async Task<(List<PostResponseDto>, PaginationMetadata)> GetPostsByStatusAsync(PostStatus status, int page, int size, bool isAdmin)
    {
        var query = _context.Posts.AsQueryable();

        if (isAdmin)
        {
            query = query.Where(p => p.Status == status);
        }
        else
        {
            query = query.Where(p => p.Status == PostStatus.APPROVED);
        }

        return await GetPaginatedPosts(query, page, size);
    }

    public async Task<(List<PostResponseDto>, PaginationMetadata)> GetPostsByUserAsync(long userId, int page, int size, bool isAdmin)
    {
        var query = _context.Posts.Where(p => p.CreatedById == userId);

        if (!isAdmin)
        {
            query = query.Where(p => p.Status == PostStatus.APPROVED);
        }

        return await GetPaginatedPosts(query, page, size);
    }

    public async Task<(List<PostResponseDto>, PaginationMetadata)> GetUserPostsByStatusAsync(long userId, PostStatus status, int page, int size, long requestingUserId, bool isAdmin)
    {
        if (!isAdmin && userId != requestingUserId)
        {
            throw new UnauthorizedAccessException("You can only view your own posts");
        }

        var query = _context.Posts
            .Where(p => p.CreatedById == userId && p.Status == status);

        return await GetPaginatedPosts(query, page, size);
    }

    public async Task<PostResponseDto> GetPostByIdAsync(long id)
    {
        return await GetPostResponseDto(id);
    }

    public async Task<PostResponseDto> UpdatePostAsync(long id, UpdatePostDto dto, long userId, bool isAdmin)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        if (!isAdmin && post.CreatedById != userId)
            throw new UnauthorizedAccessException("You can only update your own posts");

        post.Title = dto.Title;
        post.Content = dto.Content;
        post.Type = dto.Type;
        post.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetPostResponseDto(id);
    }

    public async Task<PostResponseDto> UpdatePostStatusAsync(long id, UpdatePostStatusDto dto)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        if (dto.Status == PostStatus.REJECTED && string.IsNullOrWhiteSpace(dto.RejectionReason))
        {
            throw new InvalidOperationException("Rejection reason is required when rejecting a post");
        }

        post.Status = dto.Status;
        post.RejectionReason = dto.Status == PostStatus.REJECTED ? dto.RejectionReason : null;
        post.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == PostStatus.RESOLVED)
        {
            post.ResolvedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return await GetPostResponseDto(id);
    }

    public async Task DeletePostAsync(long id, long userId, bool isAdmin)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null)
            throw new KeyNotFoundException("Post not found");

        if (!isAdmin && post.CreatedById != userId)
            throw new UnauthorizedAccessException("You can only delete your own posts");

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
    }

    private async Task<PostResponseDto> GetPostResponseDto(long id)
    {
        var post = await _context.Posts
            .Include(p => p.CreatedBy)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
            throw new KeyNotFoundException("Post not found");

        return new PostResponseDto
        {
            Id = post.Id,
            Title = post.Title,
            Content = post.Content,
            Type = post.Type,
            Status = post.Status,
            RejectionReason = post.RejectionReason,
            CreatedByUsername = post.CreatedBy.Username,
            CreatedById = post.CreatedById,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt,
            SubmittedAt = post.SubmittedAt,
            ResolvedAt = post.ResolvedAt
        };
    }

    private async Task<(List<PostResponseDto>, PaginationMetadata)> GetPaginatedPosts(IQueryable<Post> query, int page, int size)
    {
        var totalElements = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalElements / (double)size);

        var posts = await query
            .Include(p => p.CreatedBy)
            .OrderByDescending(p => p.CreatedAt)
            .Skip(page * size)
            .Take(size)
            .ToListAsync();

        var postDtos = posts.Select(p => new PostResponseDto
        {
            Id = p.Id,
            Title = p.Title,
            Content = p.Content,
            Type = p.Type,
            Status = p.Status,
            RejectionReason = p.RejectionReason,
            CreatedByUsername = p.CreatedBy.Username,
            CreatedById = p.CreatedById,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            SubmittedAt = p.SubmittedAt,
            ResolvedAt = p.ResolvedAt
        }).ToList();

        var pagination = new PaginationMetadata
        {
            PageNumber = page,
            PageSize = size,
            TotalElements = totalElements,
            TotalPages = totalPages,
            Last = page >= totalPages - 1
        };

        return (postDtos, pagination);
    }
}
