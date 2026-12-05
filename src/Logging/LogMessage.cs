namespace MbPlaylistsExporter.Logging;

public record LogMessage
{
    public string Message { get; set; }

    public static implicit operator LogMessage(string message) => new() { Message = message };
    public static implicit operator string(LogMessage log) => log?.Message;
}