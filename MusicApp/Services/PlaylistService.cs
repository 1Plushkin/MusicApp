using Microsoft.EntityFrameworkCore;
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services;

public class PlaylistService : IPlaylistService
{
    private readonly IDbContextFactory<MusicDbContext> _contextFactory;
    private readonly ILogger<PlaylistService> _logger;

    public PlaylistService(IDbContextFactory<MusicDbContext> contextFactory, ILogger<PlaylistService> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task<List<Playlist>> GetAllAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Playlists
                .AsNoTracking()
                .Include(p => p.PlaylistTracks!)
                    .ThenInclude(pt => pt.Track)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить список плейлистов.");
            throw;
        }
    }

    public async Task<Playlist?> GetByIdAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Playlists
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить плейлист с id {Id}.", id);
            throw;
        }
    }

    public async Task<Playlist?> GetWithTracksAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Playlists
                .AsNoTracking()
                .Include(p => p.PlaylistTracks!.OrderBy(pt => pt.Order))
                    .ThenInclude(pt => pt.Track)
                    .ThenInclude(t => t!.Artist)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить плейлист с id {Id} вместе с треками.", id);
            throw;
        }
    }

    public async Task<Playlist> AddAsync(Playlist playlist)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Playlists.Add(playlist);
            await context.SaveChangesAsync();

            return playlist;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось создать плейлист «{Name}».", playlist.Name);
            throw;
        }
    }

    public async Task UpdateAsync(Playlist playlist)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Playlists.Update(playlist);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось обновить плейлист с id {Id}.", playlist.Id);
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var playlist = await context.Playlists.FindAsync(id);
            if (playlist is not null)
            {
                context.Playlists.Remove(playlist);
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось удалить плейлист с id {Id}.", id);
            throw;
        }
    }

    public async Task AddTrackAsync(int playlistId, int trackId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var playlist = await context.Playlists
                .Include(p => p.PlaylistTracks)
                .FirstOrDefaultAsync(p => p.Id == playlistId)
                ?? throw new InvalidOperationException($"Плейлист с id {playlistId} не найден.");

            var trackExists = await context.Tracks.AnyAsync(t => t.Id == trackId);
            if (!trackExists)
            {
                throw new InvalidOperationException($"Трек с id {trackId} не найден.");
            }

            var tracks = playlist.PlaylistTracks!;
            if (tracks.Any(pt => pt.TrackId == trackId))
            {
                return;
            }

            var nextOrder = tracks.Count == 0
                ? 1
                : tracks.Max(pt => pt.Order) + 1;

            tracks.Add(new PlaylistTrack
            {
                PlaylistId = playlistId,
                TrackId = trackId,
                Order = nextOrder,
            });

            await context.SaveChangesAsync();
        }
        catch (InvalidOperationException ex)
        {
            // Ожидаемая ошибка бизнес-логики (несуществующий плейлист/трек).
            _logger.LogWarning(ex, "Невозможно добавить трек {TrackId} в плейлист {PlaylistId}.", trackId, playlistId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось добавить трек {TrackId} в плейлист {PlaylistId}.", trackId, playlistId);
            throw;
        }
    }

    public async Task RemoveTrackAsync(int playlistId, int trackId)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var playlistTracks = await context.PlaylistTracks
                .Where(pt => pt.PlaylistId == playlistId)
                .OrderBy(pt => pt.Order)
                .ToListAsync();

            var target = playlistTracks.FirstOrDefault(pt => pt.TrackId == trackId);
            if (target is null)
            {
                return;
            }

            context.PlaylistTracks.Remove(target);
            playlistTracks.Remove(target);

            for (var i = 0; i < playlistTracks.Count; i++)
            {
                playlistTracks[i].Order = i + 1;
            }

            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось удалить трек {TrackId} из плейлиста {PlaylistId}.", trackId, playlistId);
            throw;
        }
    }

    public async Task ReorderAsync(int playlistId, IReadOnlyList<int> trackIds)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var playlistTracks = await context.PlaylistTracks
                .Where(pt => pt.PlaylistId == playlistId)
                .ToListAsync();

            for (var i = 0; i < trackIds.Count; i++)
            {
                var playlistTrack = playlistTracks.FirstOrDefault(pt => pt.TrackId == trackIds[i]);
                if (playlistTrack is not null)
                {
                    playlistTrack.Order = i + 1;
                }
            }

            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось изменить порядок треков в плейлисте {PlaylistId}.", playlistId);
            throw;
        }
    }
}
