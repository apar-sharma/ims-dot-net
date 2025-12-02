namespace ims_dot_net.DTOs.Comment;

public class CommentResponseDto
{
    public long Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public long PostId { get; set; }
    public long CreatedById { get; set; }
    public string CreatedByUsername { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
