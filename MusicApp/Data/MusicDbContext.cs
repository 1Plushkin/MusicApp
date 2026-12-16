using Microsoft.EntityFrameworkCore;
using MusicApp.Models;

namespace MusicApp.Data;

public class MusicDbContext : DbContext
{
    public MusicDbContext(DbContextOptions<MusicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Artist> Artists => Set<Artist>();

    public DbSet<Track> Tracks => Set<Track>();

    public DbSet<Playlist> Playlists => Set<Playlist>();

    public DbSet<PlaylistTrack> PlaylistTracks => Set<PlaylistTrack>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);

            entity.HasIndex(a => a.Name).IsUnique();
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired();
        });

        modelBuilder.Entity<Artist>()
            .HasMany(a => a.Tracks)
            .WithOne(t => t.Artist)
            .HasForeignKey(t => t.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired();
        });

        modelBuilder.Entity<PlaylistTrack>(entity =>
        {
            entity.HasKey(pt => new { pt.PlaylistId, pt.TrackId });

            entity.HasOne(pt => pt.Playlist)
                .WithMany(p => p.PlaylistTracks)
                .HasForeignKey(pt => pt.PlaylistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pt => pt.Track)
                .WithMany()
                .HasForeignKey(pt => pt.TrackId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artist>().HasData(
            new Artist { Id = 1, Name = "Linkin Park", Country = "United States", Description = "Американская рок-группа из Калифорнии." },
            new Artist { Id = 2, Name = "Fort Minor", Country = "United States", Description = "Хип-хоп-сайд-проект Майка Шиноды." },
            new Artist { Id = 3, Name = "Mike Shinoda", Country = "United States", Description = "Вокалист Linkin Park и сольный исполнитель." });

        modelBuilder.Entity<Track>().HasData(
            new Track { Id = 1, Title = "Numb", ArtistId = 1, Album = "Meteora", Genre = "Альтернативный рок", Year = 2003, Duration = TimeSpan.FromSeconds(187), DateAdded = new DateTime(2026, 1, 1) },
            new Track { Id = 2, Title = "In the End", ArtistId = 1, Album = "Hybrid Theory", Genre = "Альтернативный рок", Year = 2000, Duration = TimeSpan.FromSeconds(216), DateAdded = new DateTime(2026, 1, 2) },
            new Track { Id = 3, Title = "What I've Done", ArtistId = 1, Album = "Minutes to Midnight", Genre = "Альтернативный рок", Year = 2007, Duration = TimeSpan.FromSeconds(205), DateAdded = new DateTime(2026, 1, 3) },
            new Track { Id = 4, Title = "Faint", ArtistId = 1, Album = "Meteora", Genre = "Альтернативный рок", Year = 2003, Duration = TimeSpan.FromSeconds(162), DateAdded = new DateTime(2026, 1, 4) },
            new Track { Id = 5, Title = "Remember the Name", ArtistId = 2, Album = "The Rising Tied", Genre = "Рэп", Year = 2005, Duration = TimeSpan.FromSeconds(230), DateAdded = new DateTime(2026, 1, 5) },
            new Track { Id = 6, Title = "Where'd You Go", ArtistId = 2, Album = "The Rising Tied", Genre = "Рэп", Year = 2005, Duration = TimeSpan.FromSeconds(235), DateAdded = new DateTime(2026, 1, 6) },
            new Track { Id = 7, Title = "Welcome", ArtistId = 2, Album = "Welcome", Genre = "Рэп", Year = 2005, Duration = TimeSpan.FromSeconds(213), DateAdded = new DateTime(2026, 1, 7) },
            new Track { Id = 8, Title = "Crossing a Line", ArtistId = 3, Album = "Post Traumatic", Genre = "Рэп", Year = 2018, Duration = TimeSpan.FromSeconds(237), DateAdded = new DateTime(2026, 1, 8) },
            new Track { Id = 9, Title = "Ghosts", ArtistId = 3, Album = "Post Traumatic", Genre = "Рэп", Year = 2018, Duration = TimeSpan.FromSeconds(202), DateAdded = new DateTime(2026, 1, 9) },
            new Track { Id = 10, Title = "Make It Up as I Go", ArtistId = 3, Album = "Post Traumatic", Genre = "Рэп", Year = 2018, Duration = TimeSpan.FromSeconds(210), DateAdded = new DateTime(2026, 1, 10) });

        modelBuilder.Entity<Playlist>().HasData(
            new Playlist { Id = 1, Name = "Favorites", Description = "Мои любимые треки", CreatedAt = new DateTime(2026, 1, 1) });

        modelBuilder.Entity<PlaylistTrack>().HasData(
            new PlaylistTrack { PlaylistId = 1, TrackId = 2, Order = 1 },
            new PlaylistTrack { PlaylistId = 1, TrackId = 5, Order = 2 },
            new PlaylistTrack { PlaylistId = 1, TrackId = 8, Order = 3 });
    }
}
