using MusicApp.Models;

namespace MusicApp.Services;

public enum TrackSortBy
{
    Title,

    Artist,

    Album,

    Genre,

    Year,

    Duration,

    DateAdded
}

public interface ITrackService
{
    Task<List<Track>> GetAllAsync(
        string? search = null,
        string? genre = null,
        int? year = null,
        TrackSortBy sortBy = TrackSortBy.Title,
        bool descending = false,
        int page = 1,
        int pageSize = 20);

    Task<int> GetCountAsync(string? search = null, string? genre = null, int? year = null);

    Task<List<string>> GetGenresAsync();

    Task<List<int>> GetYearsAsync();

    Task<Track?> GetByIdAsync(int id);

    Task<Track> AddAsync(Track track);

    Task UpdateAsync(Track track);

    Task DeleteAsync(int id);
}
