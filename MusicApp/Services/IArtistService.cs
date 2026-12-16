using MusicApp.Models;

namespace MusicApp.Services;

public interface IArtistService
{
    Task<List<Artist>> GetAllAsync();

    Task<Artist?> GetByIdAsync(int id);

    Task<Artist> AddAsync(Artist artist);

    Task UpdateAsync(Artist artist);

    Task DeleteAsync(int id);

    Task<bool> NameExistsAsync(string name, int? excludingId = null);
}
