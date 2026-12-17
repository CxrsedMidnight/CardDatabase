namespace CardCollector.Api;

public interface IFileLogger
{
    Task LogInfoAsync(string message);
    Task LogWarningAsync(string message, Exception? ex = null);
    Task LogErrorAsync(string message, Exception? ex = null);
}