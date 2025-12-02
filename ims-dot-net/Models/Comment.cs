using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ims_dot_net.Models;

[Table("comments")]
public class Comment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    [ForeignKey("Post")]
    public long PostId { get; set; }

    [JsonIgnore]
    public Post Post { get; set; } = null!;

    [Required]
    [ForeignKey("CreatedBy")]
    public long CreatedById { get; set; }

    [JsonIgnore]
    public User CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
