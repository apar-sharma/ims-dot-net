namespace ims_dot_net.DTOs.Dashboard;

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int NewUsersThisMonth { get; set; }
    public int AdminCount { get; set; }
    public int TotalPosts { get; set; }
    public int PostsThisMonth { get; set; }
    public int PendingApprovals { get; set; }
    public int ResolvedCount { get; set; }
    public int TotalComments { get; set; }
    public int CommentsThisMonth { get; set; }
    public double AvgCommentsPerPost { get; set; }
    public double ApprovalRate { get; set; }
    public double ResolutionTimeHours { get; set; }
    public double UserEngagementRate { get; set; }
}
