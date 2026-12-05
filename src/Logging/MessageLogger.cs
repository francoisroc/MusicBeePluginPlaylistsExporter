using MbPlaylistsExporter.Messaging;
using System;

namespace MbPlaylistsExporter.Logging;

/// <summary>
/// Logger based on messaging.
/// </summary>
/// <seealso cref="ILogger" />
public class MessageLogger(IMessageService messageService, LogLevel logLevel = LogLevel.Information) : ILogger
{
    private readonly LogLevel _logLevel = logLevel;
    private readonly IMessageService _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));

    public void LogDebug(string message)
        => LogMessage(message, LogLevel.Debug);

    public void LogInfo(string message)
        => LogMessage(message, LogLevel.Information);

    public void LogError(string message)
        => LogMessage(message, LogLevel.Error);

    public void LogMessage(string message, LogLevel minLogLevel)
    {
        if (_logLevel <= minLogLevel)
            _messageService.Send<LogMessage>(message);
    }
}