using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicApp.Models;

public class Track
{
    public const int MinYear = 1900;

    public const int MaxYear = 2026;

    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Название трека обязательно.")]
    public string Title { get; set; } = string.Empty;

    [ForeignKey(nameof(Artist))]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите исполнителя.")]
    public int ArtistId { get; set; }

    public Artist? Artist { get; set; }

    public string? Album { get; set; }

    public string? Genre { get; set; }


    [Range(MinYear, MaxYear, ErrorMessage = "Год выпуска должен быть в диапазоне от 1900 до текущего года.")]
    public int Year { get; set; }

    public TimeSpan Duration { get; set; }

    public string? AudioUrl { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.Now;
}
