using Microsoft.JSInterop;
using MusicApp.Models;

namespace MusicApp.Services;

public enum PlayerStatus
{
    Stopped,

    Playing,

    Paused,
}

public class PlayerState : IAsyncDisposable
{
    private readonly IJSRuntime _js;
    private readonly ILogger<PlayerState> _logger;

    private IJSObjectReference? _module;
    private DotNetObjectReference<PlayerState>? _dotNetRef;
    private bool _disposed;

    private Track? _currentTrack;
    private List<Track> _queue = new();
    private int _currentIndex = -1;
    private PlayerStatus _status = PlayerStatus.Stopped;
    private TimeSpan _currentTime;
    private TimeSpan _duration;
    private double _volume = 0.8;

    public PlayerState(IJSRuntime js, ILogger<PlayerState> logger)
    {
        _js = js;
        _logger = logger;
    }

    public Track? CurrentTrack => _currentTrack;

    public IReadOnlyList<Track> Queue => _queue;

    public int CurrentIndex => _currentIndex;

    public PlayerStatus Status => _status;

    public bool IsPlaying => _status == PlayerStatus.Playing;

    public TimeSpan CurrentTime => _currentTime;

    public TimeSpan Duration => _duration;

    public double Volume => _volume;

    public bool HasNext => _currentIndex >= 0 && _currentIndex < _queue.Count - 1;

    public bool HasPrevious => _currentIndex > 0;

    public event Action? OnChange;

    private void Notify() => OnChange?.Invoke();

    public async Task InitializeAsync()
    {
        await EnsureModuleAsync();
    }

    public async Task PlayQueueAsync(IReadOnlyList<Track> queue, int startIndex)
    {
        if (queue is null || queue.Count == 0)
        {
            return;
        }

        _queue = queue.ToList();
        await PlayFromIndexAsync(Math.Clamp(startIndex, 0, _queue.Count - 1));
    }

    public Task PlayTrackAsync(Track track) => PlayQueueAsync(new[] { track }, 0);

    public async Task TogglePlayPauseAsync()
    {
        if (_currentTrack is null)
        {
            return;
        }

        await EnsureModuleAsync();

        if (_status == PlayerStatus.Playing)
        {
            _status = PlayerStatus.Paused;
            Notify();
            await _module!.InvokeVoidAsync("pause");
        }
        else if (_status == PlayerStatus.Paused)
        {
            _status = PlayerStatus.Playing;
            Notify();
            await _module!.InvokeVoidAsync("play", _currentTrack.AudioUrl);
        }
        else
        {
            // Остановлено после завершения последнего трека — запускаем заново.
            _status = PlayerStatus.Playing;
            _currentTime = TimeSpan.Zero;
            Notify();
            await _module!.InvokeVoidAsync("seek", 0);
            await _module!.InvokeVoidAsync("play", _currentTrack.AudioUrl);
        }
    }

    public async Task NextAsync()
    {
        if (_queue.Count == 0)
        {
            return;
        }

        await PlayFromIndexAsync(_currentIndex + 1);
    }

    public async Task PreviousAsync()
    {
        if (_currentIndex > 0)
        {
            await PlayFromIndexAsync(_currentIndex - 1);
        }
        else if (_currentTrack is not null)
        {
            await SeekAsync(TimeSpan.Zero);
        }
    }

    public async Task SeekAsync(TimeSpan position)
    {
        if (_currentTrack is null)
        {
            return;
        }

        var seconds = Math.Max(0, position.TotalSeconds);
        _currentTime = TimeSpan.FromSeconds(seconds);
        Notify();

        await EnsureModuleAsync();
        await _module!.InvokeVoidAsync("seek", seconds);
    }

    public async Task SetVolumeAsync(double volume)
    {
        _volume = Math.Clamp(volume, 0, 1);
        Notify();

        await EnsureModuleAsync();
        await _module!.InvokeVoidAsync("setVolume", _volume);
    }

    [JSInvokable]
    public Task OnTimeUpdate(double currentTime)
    {
        _currentTime = TimeSpan.FromSeconds(currentTime);
        Notify();
        return Task.CompletedTask;
    }

    [JSInvokable]
    public async Task OnEnded()
    {
        var next = _currentIndex + 1;
        if (next < _queue.Count)
        {
            await PlayFromIndexAsync(next);
        }
        else
        {
            _status = PlayerStatus.Stopped;
            _currentTime = TimeSpan.Zero;
            Notify();
        }
    }

    [JSInvokable]
    public Task OnMetadata(double duration)
    {
        if (duration > 0)
        {
            _duration = TimeSpan.FromSeconds(duration);
            Notify();
        }

        return Task.CompletedTask;
    }

    private async Task PlayFromIndexAsync(int index)
    {
        while (index >= 0 && index < _queue.Count)
        {
            var track = _queue[index];
            if (!string.IsNullOrWhiteSpace(track.AudioUrl))
            {
                _currentIndex = index;
                _currentTrack = track;
                _currentTime = TimeSpan.Zero;
                _duration = track.Duration;
                _status = PlayerStatus.Playing;
                Notify();

                await EnsureModuleAsync();
                await _module!.InvokeVoidAsync("play", track.AudioUrl);
                return;
            }

            index++;
        }

        // Воспроизводимых треков не осталось.
        _currentIndex = -1;
        _currentTrack = null;
        _currentTime = TimeSpan.Zero;
        _duration = TimeSpan.Zero;
        _status = PlayerStatus.Stopped;
        Notify();
    }

    private async Task EnsureModuleAsync()
    {
        if (_module is not null)
        {
            return;
        }

        try
        {
            _dotNetRef = DotNetObjectReference.Create(this);
            _module = await _js.InvokeAsync<IJSObjectReference>("import", "./js/player.js");
            await _module.InvokeVoidAsync("init", _dotNetRef);
            await _module.InvokeVoidAsync("setVolume", _volume);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось инициализировать JS-модуль плеера.");
            _dotNetRef?.Dispose();
            _dotNetRef = null;
            _module = null;
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("dispose");
            }
            catch (JSDisconnectedException)
            {
                // Соединение уже закрыто — игнорируем.
                _logger.LogDebug("Соединение SignalR уже закрыто при освобождении JS-модуля плеера.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Ошибка при освобождении JS-модуля плеера.");
            }

            await _module.DisposeAsync();
            _module = null;
        }

        _dotNetRef?.Dispose();
        _dotNetRef = null;
    }
}
