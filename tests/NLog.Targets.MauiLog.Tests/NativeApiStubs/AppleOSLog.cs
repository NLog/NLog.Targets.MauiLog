namespace CoreFoundation;

public sealed class OSLog
{
    private sealed record LogState(OSLogLevel? Level, string? Message);

    private readonly AsyncLocal<LogState?> _state = new();

    public static OSLog Default { get; } = new();
    public OSLogLevel? LastLevel => _state.Value?.Level;
    public string? LastMessage => _state.Value?.Message;

    public void Reset()
    {
        _state.Value = null;
    }

    public void Log(OSLogLevel level, string message)
    {
        _state.Value = new LogState(level, message);
    }
}