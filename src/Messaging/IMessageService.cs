using System;

namespace MbPlaylistsExporter.Messaging;

/// <summary>
/// Interface for message service.
/// </summary>
public interface IMessageService
{
    /// <summary>
    /// Registers the handler for the specified message.
    /// </summary>
    /// <typeparam name="TMessage">The type of the message.</typeparam>
    /// <param name="handler">The handler.</param>
    public void Register<TMessage>(Action<TMessage> handler);

    /// <summary>
    /// Sends a message.
    /// </summary>
    /// <typeparam name="TMessage">The type of the message.</typeparam>
    public void Send<TMessage>();

    /// <summary>
    /// Sends the specified message.
    /// </summary>
    /// <typeparam name="TMessage">The type of the message.</typeparam>
    /// <param name="message">The message.</param>
    public void Send<TMessage>(TMessage message);
}