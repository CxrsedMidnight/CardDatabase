namespace CardCollector.Api;

public class FileLogger : IFileLogger
{
    private readonly string _logsDirectory;

    public FileLogger(string logsDirectory)
    {
        _logsDirectory = logsDirectory;
        Directory.CreateDirectory(_logsDirectory);
    }

    public Task LogInfoAsync(string message)
        => WriteAsync("INFO", message, ex: null);

    public Task LogWarningAsync(string message, Exception? ex = null)
        => WriteAsync("WARN", message, ex);

    public Task LogErrorAsync(string message, Exception? ex = null)
        => WriteAsync("ERROR", message, ex);

    private async Task WriteAsync(string type, string message, Exception? ex)
    {
        var now = DateTime.Now; // Of DateTime.UtcNow
        var filePath = Path.Combine(_logsDirectory, $"app-{now:yyyy-MM-dd}.log");

        var line = ex is null
            ? $"{now:yyyy-MM-dd HH:mm:ss.fff} [{type}] {message}{Environment.NewLine}"
            : $"{now:yyyy-MM-dd HH:mm:ss.fff} [{type}] {message} | {ex}{Environment.NewLine}";

        await File.AppendAllTextAsync(filePath, line);
    }
}