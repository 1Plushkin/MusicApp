using System.ComponentModel.DataAnnotations;

namespace MusicApp.Models;


public class Playlist
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Название плейлиста обязательно.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<PlaylistTrack>? PlaylistTracks { get; set; }

    public TimeSpan GetTotalDuration()
    {
        if (PlaylistTracks is null)
        {
            return TimeSpan.Zero;
        }

        var total = TimeSpan.Zero;
        foreach (var playlistTrack in PlaylistTracks)
        {
            total += playlistTrack.Track?.Duration ?? TimeSpan.Zero;
        }

        return total;
    }
}
