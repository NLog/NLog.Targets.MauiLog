namespace Android.Util;

public static class Log
{
    private sealed record LogState(string? Method, string? Category, string? Message, Java.Lang.Throwable? Throwable);

    private static readonly AsyncLocal<LogState?> _state = new();

    public static string? LastMethod => _state.Value?.Method;
    public static string? LastCategory => _state.Value?.Category;
    public static string? LastMessage => _state.Value?.Message;
    public static Java.Lang.Throwable? LastThrowable => _state.Value?.Throwable;

    public static void Reset()
    {
        _state.Value = null;
    }

    public static int Verbose(string category, string message) => Record("Verbose", category, null, message);
    public static int Verbose(string category, Java.Lang.Throwable throwable, string message) => Record("Verbose", category, throwable, message);
    public static int Debug(string category, string message) => Record("Debug", category, null, message);
    public static int Debug(string category, Java.Lang.Throwable throwable, string message) => Record("Debug", category, throwable, message);
    public static int Info(string category, string message) => Record("Info", category, null, message);
    public static int Info(string category, Java.Lang.Throwable throwable, string message) => Record("Info", category, throwable, message);
    public static int Warn(string category, string message) => Record("Warn", category, null, message);
    public static int Warn(string category, Java.Lang.Throwable throwable, string message) => Record("Warn", category, throwable, message);
    public static int Error(string category, string message) => Record("Error", category, null, message);
    public static int Error(string category, Java.Lang.Throwable throwable, string message) => Record("Error", category, throwable, message);
    public static int Wtf(string category, string message) => Record("Wtf", category, null, message);
    public static int Wtf(string category, Java.Lang.Throwable throwable, string message) => Record("Wtf", category, throwable, message);

    private static int Record(string method, string category, Java.Lang.Throwable? throwable, string message)
    {
        _state.Value = new LogState(method, category, message, throwable);
        return 0;
    }
}