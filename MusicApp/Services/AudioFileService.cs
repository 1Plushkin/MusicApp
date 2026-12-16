using Microsoft.AspNetCore.Components.Forms;

namespace MusicApp.Services;

public class AudioFileService : IAudioFileService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3",
        ".wav",
        ".ogg",
    };

    public const long MaxFileSize = 20 * 1024 * 1024;

    private readonly IWebHostEnvironment _env;
    private readonly ILogger<AudioFileService> _logger;

    public AudioFileService(IWebHostEnvironment env, ILogger<AudioFileService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<string> SaveAsync(IBrowserFile file)
    {
        var extension = Path.GetExtension(file.Name);
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Недопустимый формат файла. Разрешены только MP3, WAV и OGG.");
        }

        if (file.Size > MaxFileSize)
        {
            throw new InvalidOperationException("Файл слишком большой. Максимальный размер — 20 МБ.");
        }

        try
        {
            var uploadsDirectory = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDirectory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(uploadsDirectory, fileName);

            await using var input = file.OpenReadStream(MaxFileSize);
            await using var output = File.Create(fullPath);
            await input.CopyToAsync(output);

            _logger.LogInformation("Аудиофайл «{OriginalName}» сохранён как {FileName}.", file.Name, fileName);

            return $"/uploads/{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось сохранить загруженный аудиофайл «{FileName}».", file.Name);
            throw;
        }
    }
}
