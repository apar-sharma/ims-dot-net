using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ims_dot_net.Models.Enums;

namespace ims_dot_net.Models;

[Table("posts")]
public class Post
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    public PostTag Type { get; set; } = PostTag.ISSUE;

    [Required]
    public PostStatus Status { get; set; } = PostStatus.PENDING_APPROVAL;

    public string? RejectionReason { get; set; }

    [Required]
    [ForeignKey("CreatedBy")]
    public long CreatedById { get; set; }

    [JsonIgnore]
    public User CreatedBy { get; set; } = null!;

    [JsonIgnore]
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SubmittedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }
}
