using Microsoft.AspNetCore.Components.Forms;

namespace MusicApp.Services;

public interface IAudioFileService
{
    Task<string> SaveAsync(IBrowserFile file);
}
