using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace MbPlaylistsExporter.Messaging;

public class MessageService : IMessageService
{
    private readonly ConcurrentDictionary<string, List<Action<object?>>> _handlers = new();

    private static string GetMessageName<TMessage>()
        => typeof(TMessage).FullName;

    public void Register<TMessage>(Action<TMessage> handler)
    {
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        string messageName = GetMessageName<TMessage>();
        if (!_handlers.TryGetValue(messageName, out var actions))
        {
            actions = [];
            actions = _handlers.GetOrAdd(messageName, actions);
        }

        actions.Add(new Action<object>(o => handler.Invoke(o == default ? default : (TMessage)o)));
    }

    public void Send<TMessage>()
    {
        string messageName = GetMessageName<TMessage>();

        if (_handlers.TryGetValue(messageName, out var actions))
        {
            foreach (var handler in actions)
            {
                handler.Invoke(null);
            }
        }
    }

    public void Send<TMessage>(TMessage message)
    {
        string messageName = GetMessageName<TMessage>();

        if (_handlers.TryGetValue(messageName, out var actions))
        {
            foreach (var handler in actions)
            {
                handler.Invoke(message);
            }
        }
    }
}