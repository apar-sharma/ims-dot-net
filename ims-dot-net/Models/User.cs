using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ims_dot_net.Models;

[Table("users")]
public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    [Required]
    [EmailAddress]
    [RegularExpression(@".+@infinite\.com$", ErrorMessage = "Email must be a valid Infinite email address")]
    public string Email { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public double PhoneNumber { get; set; }

    public ICollection<Role> Roles { get; set; } = new List<Role>();

    [JsonIgnore]
    public ICollection<Post> Posts { get; set; } = new List<Post>();

    [JsonIgnore]
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
