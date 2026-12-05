namespace MbPlaylistsExporter.Logging;

public interface ILogger
{
    void LogDebug(string message);

    void LogInfo(string message);

    void LogError(string message);
}