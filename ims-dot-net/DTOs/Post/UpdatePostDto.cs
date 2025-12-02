using System.ComponentModel.DataAnnotations;
using ims_dot_net.Models.Enums;

namespace ims_dot_net.DTOs.Post;

public class UpdatePostDto
{
    [Required]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    public PostTag Type { get; set; }
}
