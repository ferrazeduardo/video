using System;

namespace Catalogo.Messaging.Configuration;

public class RabbitMQConfiguration
{
    public const string ConfigurationSectionName = "RabbitMQ";
    public string? HostName { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? Exchange { get; set; }
}
