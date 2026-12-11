using System;
using Catalogo.Domain.Interface;
using Catalogo.Messaging.Configuration;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text.Json;

namespace Catalogo.Messaging.Producer;

public class RabbitMQProducer : IMessageProducer
{
    private readonly string _exchange;
    //Com publisherConfirmationTrackingEnabled: true, o await do BasicPublishAsync só termina quando o broker confirma a mensagem.
    private static readonly CreateChannelOptions ChannelOptions = new(
        publisherConfirmationsEnabled: true,
        publisherConfirmationTrackingEnabled: true);
    private readonly ConnectionFactory _factory;
    public RabbitMQProducer(IOptions<RabbitMQConfiguration> options)
    {
        _exchange = options.Value.Exchange ?? throw new ArgumentNullException(nameof(RabbitMQConfiguration.Exchange));

        _factory = new ConnectionFactory   
        {
            HostName = options.Value.HostName ?? throw new ArgumentNullException(nameof(RabbitMQConfiguration.HostName)),
            UserName = options.Value.UserName ?? throw new ArgumentNullException(nameof(RabbitMQConfiguration.UserName)),
            Password = options.Value.Password ?? throw new ArgumentNullException(nameof(RabbitMQConfiguration.Password))
        };
    }

    public async Task SendMessageAsync<T>(T message, CancellationToken cancellationToken) where T : class
    {
        var routingKey = EventsMapping.GetRoutingKey<T>();
        var @event = JsonSerializer.SerializeToUtf8Bytes(message);

        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await conn.CreateChannelAsync(ChannelOptions, cancellationToken: cancellationToken);

        await channel.BasicPublishAsync(exchange: _exchange, routingKey: routingKey, mandatory: true, basicProperties: new BasicProperties { Persistent = true }, body: @event, cancellationToken: cancellationToken);
    }
}
