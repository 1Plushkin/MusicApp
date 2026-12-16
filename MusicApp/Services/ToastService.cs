namespace MusicApp.Services;

public enum ToastType
{
    Success,

    Error,

    Info,
}


public sealed record Toast(Guid Id, string Message, ToastType Type, DateTimeOffset CreatedAt);

public class ToastService
{
    private readonly List<Toast> _toasts = new();

    public event Action? OnChange;

    public IReadOnlyList<Toast> Toasts => _toasts;

    public void ShowSuccess(string message) => Show(message, ToastType.Success);

    public void ShowError(string message) => Show(message, ToastType.Error);

    public void ShowInfo(string message) => Show(message, ToastType.Info);

    public void Dismiss(Guid id)
    {
        if (_toasts.RemoveAll(t => t.Id == id) > 0)
        {
            OnChange?.Invoke();
        }
    }

    private void Show(string message, ToastType type)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        _toasts.Add(new Toast(Guid.NewGuid(), message, type, DateTimeOffset.UtcNow));
        OnChange?.Invoke();
    }
}
