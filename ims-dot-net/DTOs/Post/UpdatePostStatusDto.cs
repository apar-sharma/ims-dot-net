using System.ComponentModel.DataAnnotations;
using ims_dot_net.Models.Enums;

namespace ims_dot_net.DTOs.Post;

public class UpdatePostStatusDto
{
    [Required]
    public PostStatus Status { get; set; }

    public string? RejectionReason { get; set; }
}
