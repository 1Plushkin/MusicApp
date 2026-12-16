using Microsoft.EntityFrameworkCore;
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services;

public class ArtistService : IArtistService
{
    private readonly IDbContextFactory<MusicDbContext> _contextFactory;
    private readonly ILogger<ArtistService> _logger;

    public ArtistService(IDbContextFactory<MusicDbContext> contextFactory, ILogger<ArtistService> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public async Task<List<Artist>> GetAllAsync()
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Artists
                .AsNoTracking()
                .Include(a => a.Tracks)
                .OrderBy(a => a.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить список исполнителей.");
            throw;
        }
    }

    public async Task<Artist?> GetByIdAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Artists
                .AsNoTracking()
                .Include(a => a.Tracks)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить исполнителя с id {Id}.", id);
            throw;
        }
    }

    public async Task<bool> NameExistsAsync(string name, int? excludingId = null)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var normalized = name.Trim();

            var query = context.Artists
                .AsNoTracking()
                .Where(a => a.Name == normalized);

            if (excludingId.HasValue)
            {
                query = query.Where(a => a.Id != excludingId.Value);
            }

            return await query.AnyAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось проверить существование исполнителя «{Name}».", name);
            throw;
        }
    }

    public async Task<Artist> AddAsync(Artist artist)
    {
        // Проверка дубликата — бизнес-правило, не ошибка приложения,
        // поэтому не логируется как ошибка.
        if (await NameExistsAsync(artist.Name))
        {
            throw new InvalidOperationException($"Исполнитель с именем «{artist.Name}» уже существует.");
        }

        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Artists.Add(artist);
            await context.SaveChangesAsync();

            return artist;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось добавить исполнителя «{Name}».", artist.Name);
            throw;
        }
    }

    public async Task UpdateAsync(Artist artist)
    {
        if (await NameExistsAsync(artist.Name, artist.Id))
        {
            throw new InvalidOperationException($"Исполнитель с именем «{artist.Name}» уже существует.");
        }

        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            context.Artists.Update(artist);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось обновить исполнителя с id {Id}.", artist.Id);
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var artist = await context.Artists.FindAsync(id);
            if (artist is not null)
            {
                context.Artists.Remove(artist);
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось удалить исполнителя с id {Id}.", id);
            throw;
        }
    }
}
