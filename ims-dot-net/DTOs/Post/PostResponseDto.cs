using ims_dot_net.Models.Enums;

namespace ims_dot_net.DTOs.Post;

public class PostResponseDto
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public PostTag Type { get; set; }
    public PostStatus Status { get; set; }
    public string? RejectionReason { get; set; }
    public string CreatedByUsername { get; set; } = string.Empty;
    public long CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
