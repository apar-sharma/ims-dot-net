namespace ims_dot_net.DTOs.Dashboard;

public class UserDashboardDto
{
    public int TotalPosts { get; set; }
    public int ActiveIssues { get; set; }
    public int ResolvedIssues { get; set; }
    public int TotalComments { get; set; }
    public int PostsThisMonth { get; set; }
    public double ResolutionRate { get; set; }
}
