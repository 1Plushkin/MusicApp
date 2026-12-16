using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MusicApp.Models;

[PrimaryKey(nameof(PlaylistId), nameof(TrackId))]
public class PlaylistTrack
{
    [ForeignKey(nameof(Playlist))]
    public int PlaylistId { get; set; }

    [ForeignKey(nameof(Track))]
    public int TrackId { get; set; }

    public int Order { get; set; }

    public Playlist? Playlist { get; set; }

    public Track? Track { get; set; }
}
