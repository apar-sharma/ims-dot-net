using Microsoft.EntityFrameworkCore;
using ims_dot_net.Data;
using ims_dot_net.Models.Enums;
using ims_dot_net.DTOs.Dashboard;

namespace ims_dot_net.Services;

public interface IDashboardService
{
    Task<UserDashboardDto> GetUserDashboardAsync(long userId);
    Task<AdminDashboardDto> GetAdminDashboardAsync();
}

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserDashboardDto> GetUserDashboardAsync(long userId)
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var userPosts = _context.Posts.Where(p => p.CreatedById == userId);

        var totalPosts = await userPosts.CountAsync();
        var activeIssues = await userPosts.CountAsync(p => 
            p.Type == PostTag.ISSUE && 
            (p.Status == PostStatus.APPROVED || p.Status == PostStatus.PENDING_APPROVAL));
        var resolvedIssues = await userPosts.CountAsync(p => 
            p.Type == PostTag.ISSUE && 
            p.Status == PostStatus.RESOLVED);
        var totalComments = await _context.Comments.CountAsync(c => c.CreatedById == userId);
        var postsThisMonth = await userPosts.CountAsync(p => p.CreatedAt >= startOfMonth);

        var totalIssues = activeIssues + resolvedIssues;
        var resolutionRate = totalIssues > 0 ? (resolvedIssues / (double)totalIssues) * 100 : 0;

        return new UserDashboardDto
        {
            TotalPosts = totalPosts,
            ActiveIssues = activeIssues,
            ResolvedIssues = resolvedIssues,
            TotalComments = totalComments,
            PostsThisMonth = postsThisMonth,
            ResolutionRate = Math.Round(resolutionRate, 1)
        };
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var totalUsers = await _context.Users.CountAsync();
        var newUsersThisMonth = await _context.Users.CountAsync(u => u.Posts.Any(p => p.CreatedAt >= startOfMonth));
        var adminCount = await _context.Users.CountAsync(u => u.Roles.Any(r => r.RoleName == "ADMIN"));

        var totalPosts = await _context.Posts.CountAsync();
        var postsThisMonth = await _context.Posts.CountAsync(p => p.CreatedAt >= startOfMonth);
        var pendingApprovals = await _context.Posts.CountAsync(p => p.Status == PostStatus.PENDING_APPROVAL);
        var resolvedCount = await _context.Posts.CountAsync(p => p.Status == PostStatus.RESOLVED);

        var totalComments = await _context.Comments.CountAsync();
        var commentsThisMonth = await _context.Comments.CountAsync(c => c.CreatedAt >= startOfMonth);
        var avgCommentsPerPost = totalPosts > 0 ? totalComments / (double)totalPosts : 0;

        var approvedPosts = await _context.Posts.CountAsync(p => 
            p.Status == PostStatus.APPROVED || p.Status == PostStatus.RESOLVED);
        var approvalRate = totalPosts > 0 ? (approvedPosts / (double)totalPosts) * 100 : 0;

        var resolvedPosts = await _context.Posts
            .Where(p => p.Status == PostStatus.RESOLVED && p.SubmittedAt != null && p.ResolvedAt != null)
            .Select(p => new { p.SubmittedAt, p.ResolvedAt })
            .ToListAsync();

        var resolutionTimeHours = resolvedPosts.Any()
            ? resolvedPosts.Average(p => (p.ResolvedAt!.Value - p.SubmittedAt!.Value).TotalHours)
            : 0;

        var activeUsers = await _context.Users.CountAsync(u => 
            u.Posts.Any(p => p.CreatedAt >= startOfMonth) || 
            u.Comments.Any(c => c.CreatedAt >= startOfMonth));
        var userEngagementRate = totalUsers > 0 ? (activeUsers / (double)totalUsers) * 100 : 0;

        return new AdminDashboardDto
        {
            TotalUsers = totalUsers,
            NewUsersThisMonth = newUsersThisMonth,
            AdminCount = adminCount,
            TotalPosts = totalPosts,
            PostsThisMonth = postsThisMonth,
            PendingApprovals = pendingApprovals,
            ResolvedCount = resolvedCount,
            TotalComments = totalComments,
            CommentsThisMonth = commentsThisMonth,
            AvgCommentsPerPost = Math.Round(avgCommentsPerPost, 1),
            ApprovalRate = Math.Round(approvalRate, 1),
            ResolutionTimeHours = Math.Round(resolutionTimeHours, 1),
            UserEngagementRate = Math.Round(userEngagementRate, 1)
        };
    }
}
