using Microsoft.EntityFrameworkCore;
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services;

public class TrackService : ITrackService
{
    private readonly IDbContextFactory<MusicDbContext> _contextFactory;
    private readonly ILogger<TrackService> _logger;

    public TrackService(IDbContextFactory<MusicDbContext> contextFactory, ILogger<TrackService> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task<List<Track>> GetAllAsync(
        string? search = null,
        string? genre = null,
        int? year = null,
        TrackSortBy sortBy = TrackSortBy.Title,
        bool descending = false,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var query = ApplyFilters(
                context.Tracks
                    .AsNoTracking()
                    .Include(t => t.Artist)
                    .AsQueryable(),
                search,
                genre,
                year);

            if (page < 1)
            {
                page = 1;
            }

            if (pageSize < 1)
            {
                pageSize = 20;
            }

            if (sortBy == TrackSortBy.Duration)
            {
                var tracks = await query.ToListAsync();
                return (descending
                        ? tracks.OrderByDescending(t => t.Duration)
                        : tracks.OrderBy(t => t.Duration))
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            query = sortBy switch
            {
                TrackSortBy.Title => descending
                    ? query.OrderByDescending(t => t.Title)
                    : query.OrderBy(t => t.Title),
                TrackSortBy.Artist => descending
                    ? query.OrderByDescending(t => t.Artist!.Name)
                    : query.OrderBy(t => t.Artist!.Name),
                TrackSortBy.Album => descending
                    ? query.OrderByDescending(t => t.Album)
                    : query.OrderBy(t => t.Album),
                TrackSortBy.Genre => descending
                    ? query.OrderByDescending(t => t.Genre)
                    : query.OrderBy(t => t.Genre),
                TrackSortBy.Year => descending
                    ? query.OrderByDescending(t => t.Year)
                    : query.OrderBy(t => t.Year),
                TrackSortBy.DateAdded => descending
                    ? query.OrderByDescending(t => t.DateAdded)
                    : query.OrderBy(t => t.DateAdded),
                _ => query.OrderBy(t => t.Title),
            };

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить список треков (search={Search}, genre={Genre}, year={Year}, page={Page}, pageSize={PageSize}).",
                search, genre, year, page, pageSize);
            throw;
        }
    }

    public async Task<int> GetCountAsync(string? search = null, string? genre = null, int? year = null)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await ApplyFilters(
                context.Tracks.AsNoTracking().AsQueryable(),
                search,
                genre,
                year)
                .CountAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось подсчитать количество треков (search={Search}, genre={Genre}, year={Year}).",
                search, genre, year);
            throw;
        }
    }

    public async Task<List<string>> GetGenresAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Tracks
                .AsNoTracking()
                .Where(t => t.Genre != null)
                .Select(t => t.Genre!)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить список жанров.");
            throw;
        }
    }

    public async Task<List<int>> GetYearsAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Tracks
                .AsNoTracking()
                .Select(t => t.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить список годов выпуска.");
            throw;
        }
    }

    public async Task<Track?> GetByIdAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Tracks
                .AsNoTracking()
                .Include(t => t.Artist)
                .FirstOrDefaultAsync(t => t.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить трек с id {Id}.", id);
            throw;
        }
    }

    public async Task<Track> AddAsync(Track track)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Tracks.Add(track);
            await context.SaveChangesAsync();

            return track;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось добавить трек «{Title}».", track.Title);
            throw;
        }
    }

    public async Task UpdateAsync(Track track)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Tracks.Update(track);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось обновить трек с id {Id}.", track.Id);
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var track = await context.Tracks.FindAsync(id);
            if (track is not null)
            {
                context.Tracks.Remove(track);
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось удалить трек с id {Id}.", id);
            throw;
        }
    }

    private static IQueryable<Track> ApplyFilters(
        IQueryable<Track> query,
        string? search,
        string? genre,
        int? year)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t =>
                t.Title.Contains(term) ||
                (t.Artist != null && t.Artist.Name.Contains(term)) ||
                (t.Album != null && t.Album.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(t => t.Genre == genre);
        }

        if (year.HasValue)
        {
            query = query.Where(t => t.Year == year.Value);
        }

        return query;
    }
}
