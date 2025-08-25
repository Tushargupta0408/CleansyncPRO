using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Feedback
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string? FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string? LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string? Email { get; set; } = string.Empty;

    [Range(1, 5)]
    public int? Rating { get; set; }

    [MaxLength(1000)]
    public string? Message { get; set; } = string.Empty;

    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;


    public string? Role { get; set; }
}
