using System;
using Catalogo.Domain.Events;

namespace Catalogo.Messaging.Configuration;

public static class EventsMapping
{
    private readonly static Dictionary<string, string> _routingKeys = new Dictionary<string, string>
    {
        {typeof(VideoUploadedEvent).Name, "video.created"},
    };

    public static string GetRoutingKey<T>() => _routingKeys[typeof(T).Name];
}
