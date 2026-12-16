using MusicApp.Models;

namespace MusicApp.Services;

public interface IPlaylistService
{
    Task<List<Playlist>> GetAllAsync();

    Task<Playlist?> GetByIdAsync(int id);

    Task<Playlist?> GetWithTracksAsync(int id);

    Task<Playlist> AddAsync(Playlist playlist);

    Task UpdateAsync(Playlist playlist);

    Task DeleteAsync(int id);

    Task AddTrackAsync(int playlistId, int trackId);

    Task RemoveTrackAsync(int playlistId, int trackId);

    Task ReorderAsync(int playlistId, IReadOnlyList<int> trackIds);
}
