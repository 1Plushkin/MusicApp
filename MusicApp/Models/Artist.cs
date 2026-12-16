using System.ComponentModel.DataAnnotations;

namespace MusicApp.Models;

public class Artist
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя исполнителя обязательно.")]
    [MaxLength(100, ErrorMessage = "Имя исполнителя не может превышать 100 символов.")]
    public string Name { get; set; } = string.Empty;

    public string? Country { get; set; }

    public string? Description { get; set; }

    public ICollection<Track>? Tracks { get; set; }
}
