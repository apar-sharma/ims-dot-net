using System.ComponentModel.DataAnnotations;

namespace ims_dot_net.DTOs.Comment;

public class CreateCommentDto
{
    [Required]
    public string Content { get; set; } = string.Empty;
}
